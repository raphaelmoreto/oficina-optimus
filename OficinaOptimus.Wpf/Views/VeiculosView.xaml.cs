using OficinaOptimus.Application.Dtos.Veiculos;
using OficinaOptimus.Application.Interfaces.Services.Clientes;
using OficinaOptimus.Application.Interfaces.Services.Veiculos;
using OficinaOptimus.Wpf.Controles;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace OficinaOptimus.Wpf.Views
{
    public partial class VeiculosView : UserControl
    {
        private readonly IVeiculoService veiculoService;

        // O MODAL PRECISA DELE PARA MONTAR A LISTA DE CLIENTES
        private readonly IClienteService clienteService;

        // ESPERA O USUÁRIO PARAR DE DIGITAR ANTES DE PESQUISAR, PARA NÃO IR AO BANCO A CADA LETRA
        private readonly DispatcherTimer timerPesquisa = new() { Interval = TimeSpan.FromMilliseconds(400) };

        private int paginaAtual = 1;

        // NÚMERO DA ÚLTIMA BUSCA FEITA. SERVE PARA DESCARTAR UMA RESPOSTA ANTIGA QUE CHEGOU ATRASADA
        private int ultimaBusca;

        public VeiculosView(IVeiculoService veiculoService, IClienteService clienteService)
        {
            InitializeComponent();
            this.veiculoService = veiculoService;
            this.clienteService = clienteService;

            timerPesquisa.Tick += async (_, _) =>
            {
                timerPesquisa.Stop();

                // PESQUISA NOVA SEMPRE COMEÇA DA PÁGINA 1
                await CarregarVeiculos(1);
            };

            Loaded += async (_, _) => await CarregarVeiculos(1);
        }

        // ===== LISTA =====

        private async Task CarregarVeiculos(int pagina)
        {
            var busca = ++ultimaBusca;

            try
            {
                var resultado = await veiculoService.GetPaginacao(TxtPesquisa.Text.Trim(), pagina);

                // ENQUANTO ESTA BUSCA RODAVA, COMEÇOU OUTRA MAIS NOVA: IGNORA ESTA
                if (busca != ultimaBusca)
                    return;

                paginaAtual = resultado.PaginaAtual;

                GridVeiculos.ItemsSource = resultado.Itens.ToList();
                TxtTotal.Text = $"{resultado.TotalItens} veículo(s)";
                Paginacao.Atualizar(resultado.PaginaAtual, resultado.TotalPaginas);
            }
            catch (Exception)
            {
                MostrarMensagem("NÃO FOI POSSÍVEL CARREGAR OS VEÍCULOS", erro: true);
            }
        }

        // CADA LETRA DIGITADA REINICIA A CONTAGEM DO TIMER
        private void TxtPesquisa_TextChanged(object sender, TextChangedEventArgs e)
        {
            timerPesquisa.Stop();
            timerPesquisa.Start();
        }

        private async void Paginacao_PaginaSelecionada(object? sender, int pagina) => await CarregarVeiculos(pagina);

        // ===== CADASTRAR E ALTERAR (MODAL) =====

        private async void BtnCadastrar_Click(object sender, RoutedEventArgs e) => await AbrirModal();

        private async void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is VeiculosOutputDto veiculo)
                await AbrirModal(veiculo);
        }

        // SEM VEÍCULO = CADASTRO | COM VEÍCULO = ALTERAÇÃO
        private async Task AbrirModal(VeiculosOutputDto? veiculo = null)
        {
            TxtMensagem.Visibility = Visibility.Collapsed;

            var modal = new VeiculoModal(veiculoService, clienteService, veiculo) { Owner = Window.GetWindow(this) };

            if (modal.ShowDialog() != true)
                return;

            MostrarMensagem(modal.MensagemSucesso, erro: false);
            await CarregarVeiculos(paginaAtual);
        }

        // ===== EXCLUIR =====

        private async void BtnExcluir_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is not VeiculosOutputDto veiculo)
                return;

            var confirmacao = MessageBox.Show($"DESEJA EXCLUIR O VEÍCULO DE PLACA \"{veiculo.Placa}\"?", "Confirmação",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirmacao != MessageBoxResult.Yes)
                return;

            try
            {
                var resposta = await veiculoService.Delete(veiculo.Id);
                MostrarMensagem(resposta.Mensagem, erro: !resposta.Success);

                if (resposta.Success)
                    await CarregarVeiculos(paginaAtual);
            }
            catch (Exception)
            {
                MostrarMensagem("ERRO AO EXCLUIR O VEÍCULO. VERIFIQUE A CONEXÃO COM O BANCO", erro: true);
            }
        }

        // ===== MENSAGENS =====

        private void MostrarMensagem(string mensagem, bool erro)
        {
            TxtMensagem.Text = mensagem;
            TxtMensagem.Foreground = (Brush)FindResource(erro ? "BrushVermelho" : "BrushAzul");
            TxtMensagem.Visibility = Visibility.Visible;
        }
    }
}