using OficinaOptimus.Application.Dtos.Clientes;
using OficinaOptimus.Application.Interfaces.Services.Clientes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OficinaOptimus.Wpf.Views
{
    public partial class ClientesView : UserControl
    {
        private readonly IClienteService clienteService;

        // LISTA COMPLETA VINDA DO BANCO. A PESQUISA FILTRA EM CIMA DELA, SEM IR AO BANCO DE NOVO
        private List<ClienteOutputDto> clientes = [];

        public ClientesView(IClienteService clienteService)
        {
            InitializeComponent();
            this.clienteService = clienteService;

            // QUANDO A PÁGINA APARECER, CARREGA A LISTA
            Loaded += async (_, _) => await CarregarClientes();
        }

        // ===== LISTA =====

        private async Task CarregarClientes()
        {
            try
            {
                clientes = (await clienteService.GetAll()).ToList();
                AplicarFiltro();
            }
            catch (Exception)
            {
                MostrarMensagem("NÃO FOI POSSÍVEL CARREGAR OS CLIENTES", erro: true);
            }
        }

        private void AplicarFiltro()
        {
            var termo = TxtPesquisa.Text.Trim();

            var filtrados = string.IsNullOrWhiteSpace(termo)
                ? clientes
                : clientes.Where(c =>
                    c.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    c.Cnpj_Cpf.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    c.Email.Contains(termo, StringComparison.OrdinalIgnoreCase)).ToList();

            GridClientes.ItemsSource = filtrados;
            TxtTotal.Text = $"{filtrados.Count} cliente(s)";
        }

        private void TxtPesquisa_TextChanged(object sender, TextChangedEventArgs e) => AplicarFiltro();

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
            await CarregarClientes();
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
                    await CarregarClientes();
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