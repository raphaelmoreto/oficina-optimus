using OficinaOptimus.Application.Dtos.Clientes;
using OficinaOptimus.Application.Interfaces.Services.Clientes;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;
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

        // "null" = CADASTRANDO UM NOVO | COM VALOR = EDITANDO O CLIENTE DESTE "Id"
        private int? idClienteEmEdicao;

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
            TxtTotal.Text = $"{GridClientes.Items.Count} cliente(s)";
        }

        private void TxtPesquisa_TextChanged(object sender, TextChangedEventArgs e) => AplicarFiltro();

        // ===== FORMULÁRIO =====

        private async void BtnSalvar_Click(object sender, RoutedEventArgs e)
        {
            BtnSalvar.IsEnabled = false;

            try
            {
                var dto = new ClienteInputDto(TxtNome.Text, TxtCnpjCpf.Text, TxtEmail.Text, TxtTelefone.Text);

                // SE NÃO ESTÁ EDITANDO, É CADASTRO NOVO
                var resposta = idClienteEmEdicao is null
                    ? await clienteService.Insert(dto)
                    : await clienteService.Update(idClienteEmEdicao.Value, dto);

                if (!resposta.Success)
                {
                    MostrarMensagem(MontarTextoErro(resposta), erro: true);
                    return;
                }

                LimparFormulario();
                MostrarMensagem(resposta.Mensagem, erro: false);
                await CarregarClientes();
            }
            catch (Exception)
            {
                MostrarMensagem("ERRO AO SALVAR O CLIENTE. VERIFIQUE A CONEXÃO COM O BANCO", erro: true);
            }
            finally
            {
                BtnSalvar.IsEnabled = true;
            }
        }

        private void BtnLimpar_Click(object sender, RoutedEventArgs e) => LimparFormulario();

        private void LimparFormulario()
        {
            idClienteEmEdicao = null;

            TxtNome.Clear();
            TxtCnpjCpf.Clear();
            TxtEmail.Clear();
            TxtTelefone.Clear();

            TxtMensagem.Visibility = Visibility.Collapsed;
            TxtNome.Focus();
        }

        // ===== AÇÕES DA TABELA =====

        // O "DataContext" DO BOTÃO É O ITEM DA LINHA ONDE ELE ESTÁ, OU SEJA, O "ClienteOutputDto" DAQUELA LINHA
        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is not ClienteOutputDto cliente)
                return;

            idClienteEmEdicao = cliente.Id;

            TxtNome.Text = cliente.Nome;
            TxtCnpjCpf.Text = cliente.Cnpj_Cpf;
            TxtEmail.Text = cliente.Email;
            TxtTelefone.Text = cliente.Telefone;

            TxtMensagem.Visibility = Visibility.Collapsed;
            TxtNome.Focus();
        }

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

                if (!resposta.Success)
                {
                    MostrarMensagem(MontarTextoErro(resposta), erro: true);
                    return;
                }

                // SE EXCLUIU O CLIENTE QUE ESTAVA SENDO EDITADO, LIMPA O FORMULÁRIO
                if (idClienteEmEdicao == cliente.Id)
                    LimparFormulario();

                MostrarMensagem(resposta.Mensagem, erro: false);
                await CarregarClientes();
            }
            catch (Exception ex)
            {
                MostrarMensagem($"ERRO INESPERADO: {ex.Message}", erro: true);
            }
        }

        // ===== MENSAGENS =====

        // SE O SERVICE DEVOLVEU A LISTA DE ERROS DO FLUNT, MOSTRA UM POR LINHA
        private static string MontarTextoErro(IStandardResponse resposta)
        {
            return resposta.Notificacoes.Count == 0
                ? resposta.Mensagem
                : $"{resposta.Mensagem}\n• {string.Join("\n• ", resposta.Notificacoes)}";
        }

        private void MostrarMensagem(string mensagem, bool erro)
        {
            TxtMensagem.Text = mensagem;

            // "FindResource" BUSCA UMA COR DO TEMA ("Cores.xaml") PELO NOME
            TxtMensagem.Foreground = (Brush)FindResource(erro ? "BrushVermelho" : "BrushAzul");
            TxtMensagem.Visibility = Visibility.Visible;
        }
    }
}