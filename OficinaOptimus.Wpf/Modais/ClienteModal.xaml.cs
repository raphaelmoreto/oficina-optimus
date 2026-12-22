using OficinaOptimus.Application.Dtos.Clientes;
using OficinaOptimus.Application.Interfaces.Services.Clientes;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;
using System.Windows;

namespace OficinaOptimus.Wpf.Views
{
    public partial class ClienteModal : Window
    {
        private readonly IClienteService clienteService;

        // "null" = CADASTRANDO UM NOVO | COM VALOR = ALTERANDO O CLIENTE DESTE "Id"
        private readonly int? idCliente;

        // A "ClientesView" LÊ ESTA MENSAGEM DEPOIS QUE O MODAL FECHA
        public string MensagemSucesso { get; private set; } = string.Empty;

        // SEM CLIENTE = CADASTRO | COM CLIENTE = ALTERAÇÃO
        public ClienteModal(IClienteService clienteService, ClienteOutputDto? cliente = null)
        {
            InitializeComponent();
            this.clienteService = clienteService;

            if (cliente is not null)
            {
                idCliente = cliente.Id;
                TxtTitulo.Text = "Alterar cliente";
                TxtNome.Text = cliente.Nome;
                TxtCnpjCpf.Text = cliente.Cnpj_Cpf;
                TxtEmail.Text = cliente.Email;
                TxtTelefone.Text = cliente.Telefone;
            }

            Loaded += (_, _) => TxtNome.Focus();
        }

        private async void BtnSalvar_Click(object sender, RoutedEventArgs e)
        {
            // TRAVA OS BOTÕES PARA NÃO SALVAR DUAS VEZES NEM CANCELAR NO MEIO DO SALVAMENTO
            BtnSalvar.IsEnabled = false;
            BtnCancelar.IsEnabled = false;
            TxtErro.Visibility = Visibility.Collapsed;

            try
            {
                var dto = new ClienteInputDto(TxtNome.Text, TxtCnpjCpf.Text, TxtEmail.Text, TxtTelefone.Text);

                var resposta = idCliente is null
                    ? await clienteService.Insert(dto)
                    : await clienteService.Update(idCliente.Value, dto);

                // DEU ERRO: O MODAL CONTINUA ABERTO, COM TUDO O QUE FOI DIGITADO
                if (!resposta.Success)
                {
                    MostrarErro(MontarTextoErro(resposta));
                    return;
                }

                MensagemSucesso = resposta.Mensagem;

                // FECHA O MODAL E FAZ O "ShowDialog()" DEVOLVER "true"
                DialogResult = true;
            }
            catch (Exception)
            {
                MostrarErro("ERRO AO SALVAR O CLIENTE. VERIFIQUE A CONEXÃO COM O BANCO");
            }
            finally
            {
                BtnSalvar.IsEnabled = true;
                BtnCancelar.IsEnabled = true;
            }
        }

        // SE O SERVICE DEVOLVEU A LISTA DE NOTIFICAÇÕES, MOSTRA UMA POR LINHA
        private static string MontarTextoErro(IStandardResponse resposta)
        {
            return resposta.Notificacoes.Count == 0
                ? resposta.Mensagem
                : $"{resposta.Mensagem}\n• {string.Join("\n• ", resposta.Notificacoes)}";
        }

        private void MostrarErro(string mensagem)
        {
            TxtErro.Text = mensagem;
            TxtErro.Visibility = Visibility.Visible;
        }
    }
}