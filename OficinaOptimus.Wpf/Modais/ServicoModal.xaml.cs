using OficinaOptimus.Application.Dtos.Servicos;
using OficinaOptimus.Application.Interfaces.Services.Servicos;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;
using System.Globalization;
using System.Windows;

namespace OficinaOptimus.Wpf.Views
{
    public partial class ServicoModal : Window
    {
        // NO BRASIL A VÍRGULA SEPARA OS CENTAVOS. FIXAMOS "pt-BR" PARA NÃO DEPENDER DO IDIOMA DO WINDOWS
        private static readonly CultureInfo CulturaBrasil = new("pt-BR");

        private readonly IServicoService servicoService;

        // "null" = CADASTRANDO UM NOVO | COM VALOR = ALTERANDO O SERVIÇO DESTE "Id"
        private readonly int? idServico;

        // A "ServicosView" LÊ ESTA MENSAGEM DEPOIS QUE O MODAL FECHA
        public string MensagemSucesso { get; private set; } = string.Empty;

        public ServicoModal(IServicoService servicoService, ServicosOutputDto? servico = null)
        {
            InitializeComponent();
            this.servicoService = servicoService;

            if (servico is not null)
            {
                idServico = servico.Id;
                TxtTitulo.Text = "Alterar serviço";
                TxtNome.Text = servico.Nome;
                TxtPreco.Text = servico.Preco.ToString("F2", CulturaBrasil); // "F2" = DUAS CASAS: 1800,00
            }

            Loaded += (_, _) => TxtNome.Focus();
        }

        private async void BtnSalvar_Click(object sender, RoutedEventArgs e)
        {
            TxtErro.Visibility = Visibility.Collapsed;

            // "AllowDecimalPoint" ACEITA SÓ NÚMEROS E A VÍRGULA. SEM ISSO, "180.50" SERIA LIDO COMO 18050,
            // PORQUE EM PORTUGUÊS O PONTO É SEPARADOR DE MILHAR
            if (!decimal.TryParse(TxtPreco.Text.Trim(), NumberStyles.AllowDecimalPoint, CulturaBrasil, out var preco))
            {
                MostrarErro("PREÇO INVÁLIDO. USE SÓ NÚMEROS E VÍRGULA PARA OS CENTAVOS. EXEMPLO: 1500,00");
                return;
            }

            BtnSalvar.IsEnabled = false;
            BtnCancelar.IsEnabled = false;

            try
            {
                var dto = new ServicosInputDto(TxtNome.Text, preco);

                var resposta = idServico is null
                    ? await servicoService.Insert(dto)
                    : await servicoService.Update(idServico.Value, dto);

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
                MostrarErro("ERRO AO SALVAR O SERVIÇO. VERIFIQUE A CONEXÃO COM O BANCO");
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