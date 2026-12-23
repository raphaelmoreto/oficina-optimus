using OficinaOptimus.Application.Dtos.Clientes;
using OficinaOptimus.Application.Interfaces.Services.Clientes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace OficinaOptimus.Wpf.Views
{
    public partial class ClientesView : UserControl
    {
        private readonly IClienteService clienteService;

        // ESPERA O USUÁRIO PARAR DE DIGITAR ANTES DE PESQUISAR, PARA NÃO IR AO BANCO A CADA LETRA
        private readonly DispatcherTimer timerPesquisa = new() { Interval = TimeSpan.FromMilliseconds(400) };

        private int paginaAtual = 1;

        // NÚMERO DA ÚLTIMA BUSCA FEITA. SERVE PARA DESCARTAR UMA RESPOSTA ANTIGA QUE CHEGOU ATRASADA
        private int ultimaBusca;

        public ClientesView(IClienteService clienteService)
        {
            InitializeComponent();
            this.clienteService = clienteService;

            timerPesquisa.Tick += async (_, _) =>
            {
                timerPesquisa.Stop();

                // PESQUISA NOVA SEMPRE COMEÇA DA PÁGINA 1
                await CarregarClientes(1);
            };

            // QUANDO A PÁGINA APARECER, CARREGA A LISTA
            Loaded += async (_, _) => await CarregarClientes(1);
        }

        // ===== LISTA =====

        private async Task CarregarClientes(int pagina)
        {
            var busca = ++ultimaBusca;

            try
            {
                var resultado = await clienteService.GetPaginacao(TxtPesquisa.Text.Trim(), pagina);

                // ENQUANTO ESTA BUSCA RODAVA, COMEÇOU OUTRA MAIS NOVA: IGNORA ESTA
                if (busca != ultimaBusca)
                    return;

                // USAMOS A PÁGINA QUE O SERVICE DEVOLVEU, PORQUE ELE PODE TER VOLTADO PARA A ÚLTIMA EXISTENTE
                paginaAtual = resultado.PaginaAtual;

                GridClientes.ItemsSource = resultado.Itens.ToList();
                TxtTotal.Text = $"{resultado.TotalItens} cliente(s)";
                Paginacao.Atualizar(resultado.PaginaAtual, resultado.TotalPaginas);
            }
            catch (Exception)
            {
                MostrarMensagem("NÃO FOI POSSÍVEL CARREGAR OS CLIENTES", erro: true);
            }
        }

        // CADA LETRA DIGITADA REINICIA A CONTAGEM DO TIMER
        private void TxtPesquisa_TextChanged(object sender, TextChangedEventArgs e)
        {
            timerPesquisa.Stop();
            timerPesquisa.Start();
        }

        private async void Paginacao_PaginaSelecionada(object? sender, int pagina) => await CarregarClientes(pagina);

        // ===== CADASTRAR E ALTERAR (MODAL) =====

        private async void BtnCadastrar_Click(object sender, RoutedEventArgs e) => await AbrirModal();

        // O "DataContext" DO BOTÃO É O "ClienteOutputDto" DA LINHA ONDE ELE ESTÁ
        private async void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is ClienteOutputDto cliente)
                await AbrirModal(cliente);
        }

        // SEM CLIENTE = CADASTRO | COM CLIENTE = ALTERAÇÃO
        private async Task AbrirModal(ClienteOutputDto? cliente = null)
        {
            TxtMensagem.Visibility = Visibility.Collapsed;

            // "Owner" É A JANELA DONA DO MODAL: ELE ABRE CENTRALIZADO NELA E ELA FICA BLOQUEADA ATÉ ELE FECHAR
            var modal = new ClienteModal(clienteService, cliente) { Owner = Window.GetWindow(this) };

            // CANCELAR OU ESC DEVOLVEM "false": NÃO HÁ NADA PARA ATUALIZAR
            if (modal.ShowDialog() != true)
                return;

            MostrarMensagem(modal.MensagemSucesso, erro: false);
            await CarregarClientes(paginaAtual);
        }

        // ===== EXCLUIR =====

        private async void BtnExcluir_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is not ClienteOutputDto cliente)
                return;

            var confirmacao = MessageBox.Show($"DESEJA EXCLUIR O CLIENTE \"{cliente.Nome}\"?", "Confirmação",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirmacao != MessageBoxResult.Yes)
                return;

            try
            {
                var resposta = await clienteService.Delete(cliente.Id);
                MostrarMensagem(resposta.Mensagem, erro: !resposta.Success);

                if (resposta.Success)
                    await CarregarClientes(paginaAtual);
            }
            catch (Exception)
            {
                MostrarMensagem("ERRO AO EXCLUIR O CLIENTE. VERIFIQUE A CONEXÃO COM O BANCO", erro: true);
            }
        }

        // ===== MENSAGENS =====

        private void MostrarMensagem(string mensagem, bool erro)
        {
            TxtMensagem.Text = mensagem;

            // "FindResource" BUSCA UMA COR DO TEMA ("Cores.xaml") PELO NOME
            TxtMensagem.Foreground = (Brush)FindResource(erro ? "BrushVermelho" : "BrushAzul");
            TxtMensagem.Visibility = Visibility.Visible;
        }
    }
}