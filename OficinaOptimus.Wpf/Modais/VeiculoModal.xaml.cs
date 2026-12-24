using OficinaOptimus.Application.Dtos._base;
using OficinaOptimus.Application.Dtos.Veiculos;
using OficinaOptimus.Application.Interfaces.Services.Clientes;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;
using OficinaOptimus.Application.Interfaces.Services.Veiculos;
using System.Windows;

namespace OficinaOptimus.Wpf.Views
{
    public partial class VeiculoModal : Window
    {
        private readonly IVeiculoService veiculoService;
        private readonly IClienteService clienteService;

        // "null" = CADASTRANDO UM NOVO | COM VALOR = ALTERANDO ESTE VEÍCULO
        private readonly VeiculosOutputDto? veiculo;

        // A "VeiculosView" LÊ ESTA MENSAGEM DEPOIS QUE O MODAL FECHA
        public string MensagemSucesso { get; private set; } = string.Empty;

        public VeiculoModal(IVeiculoService veiculoService, IClienteService clienteService, VeiculosOutputDto? veiculo = null)
        {
            InitializeComponent();
            this.veiculoService = veiculoService;
            this.clienteService = clienteService;
            this.veiculo = veiculo;

            if (veiculo is not null)
            {
                TxtTitulo.Text = "Alterar veículo";
                TxtChassi.Text = veiculo.Chassi;
                TxtPlaca.Text = veiculo.Placa;
                TxtAno.Text = veiculo.Ano_Fabricacao.ToString();
            }

            Loaded += async (_, _) => await CarregarListas();
        }

        private async Task CarregarListas()
        {
            try
            {
                var clientes = (await clienteService.GetAll()).Select(c => new OpcaoDto(c.Id, c.Nome)).ToList();

                // SE O DONO DO VEÍCULO ESTÁ INATIVO, ELE NÃO VEM NO "GetAll". SEM ISTO O CAMPO FICARIA VAZIO
                if (veiculo is not null && clientes.All(c => c.Id != veiculo.Fk_Cliente))
                    clientes.Insert(0, new OpcaoDto(veiculo.Fk_Cliente, $"{veiculo.ClienteNome} (INATIVO)"));

                CmbCliente.ItemsSource = clientes;
                CmbModelo.ItemsSource = (await veiculoService.GetModelos()).ToList();
                CmbCor.ItemsSource = (await veiculoService.GetCores()).ToList();

                // SÓ DÁ PARA SELECIONAR DEPOIS QUE AS LISTAS ESTÃO PREENCHIDAS
                if (veiculo is not null)
                {
                    CmbCliente.SelectedValue = veiculo.Fk_Cliente;
                    CmbModelo.SelectedValue = veiculo.Fk_Modelo;
                    CmbCor.SelectedValue = veiculo.Fk_Cor;
                }

                BtnSalvar.IsEnabled = true;
                CmbCliente.Focus();
            }
            catch (Exception)
            {
                MostrarErro("NÃO FOI POSSÍVEL CARREGAR AS LISTAS. VERIFIQUE A CONEXÃO COM O BANCO");
            }
        }

        private async void BtnSalvar_Click(object sender, RoutedEventArgs e)
        {
            BtnSalvar.IsEnabled = false;
            BtnCancelar.IsEnabled = false;
            TxtErro.Visibility = Visibility.Collapsed;

            try
            {
                // SE NÃO FOR NÚMERO, "ano" FICA 0 E O "Validar()" DA ENTIDADE RECUSA
                int.TryParse(TxtAno.Text, out var ano);

                // "as int? ?? 0": SE NADA FOI ESCOLHIDO NA LISTA, VAI 0 E O "Validar()" TAMBÉM RECUSA
                var dto = new VeiculosInputDto
                (
                    TxtChassi.Text,
                    ano,
                    TxtPlaca.Text,
                    CmbCliente.SelectedValue as int? ?? 0,
                    CmbCor.SelectedValue as int? ?? 0,
                    CmbModelo.SelectedValue as int? ?? 0
                );

                var resposta = veiculo is null
                    ? await veiculoService.Insert(dto)
                    : await veiculoService.Update(veiculo.Id, dto);

                // DEU ERRO: O MODAL CONTINUA ABERTO, COM TUDO O QUE FOI DIGITADO
                if (!resposta.Success)
                {
                    MostrarErro(MontarTextoErro(resposta));
                    return;
                }

                MensagemSucesso = resposta.Mensagem;
                DialogResult = true;
            }
            catch (Exception)
            {
                MostrarErro("ERRO AO SALVAR O VEÍCULO. VERIFIQUE A CONEXÃO COM O BANCO");
            }
            finally
            {
                BtnSalvar.IsEnabled = true;
                BtnCancelar.IsEnabled = true;
            }
        }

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