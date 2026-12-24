using OficinaOptimus.Application.Dtos.Servicos;
using OficinaOptimus.Application.Interfaces.Services.Servicos;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace OficinaOptimus.Wpf.Views
{
    public partial class ServicosView : UserControl
    {
        private readonly IServicoService servicoService;

        // ESPERA O USUÁRIO PARAR DE DIGITAR ANTES DE PESQUISAR, PARA NÃO IR AO BANCO A CADA LETRA
        private readonly DispatcherTimer timerPesquisa = new() { Interval = TimeSpan.FromMilliseconds(400) };

        private int paginaAtual = 1;

        // NÚMERO DA ÚLTIMA BUSCA FEITA. SERVE PARA DESCARTAR UMA RESPOSTA ANTIGA QUE CHEGOU ATRASADA
        private int ultimaBusca;

        public ServicosView(IServicoService servicoService)
        {
            InitializeComponent();
            this.servicoService = servicoService;

            timerPesquisa.Tick += async (_, _) =>
            {
                timerPesquisa.Stop();

                // PESQUISA NOVA SEMPRE COMEÇA DA PÁGINA 1
                await CarregarServicos(1);
            };

            Loaded += async (_, _) => await CarregarServicos(1);
        }

        // ===== LISTA =====

        private async Task CarregarServicos(int pagina)
        {
            var busca = ++ultimaBusca;

            try
            {
                var resultado = await servicoService.GetPaginacao(TxtPesquisa.Text.Trim(), pagina);

                // ENQUANTO ESTA BUSCA RODAVA, COMEÇOU OUTRA MAIS NOVA: IGNORA ESTA
                if (busca != ultimaBusca)
                    return;

                paginaAtual = resultado.PaginaAtual;

                GridServicos.ItemsSource = resultado.Itens.ToList();
                TxtTotal.Text = $"{resultado.TotalItens} serviço(s)";
                Paginacao.Atualizar(resultado.PaginaAtual, resultado.TotalPaginas);
            }
            catch (Exception)
            {
                MostrarMensagem("NÃO FOI POSSÍVEL CARREGAR OS SERVIÇOS", erro: true);
            }
        }

        // CADA LETRA DIGITADA REINICIA A CONTAGEM DO TIMER
        private void TxtPesquisa_TextChanged(object sender, TextChangedEventArgs e)
        {
            timerPesquisa.Stop();
            timerPesquisa.Start();
        }

        private async void Paginacao_PaginaSelecionada(object? sender, int pagina) => await CarregarServicos(pagina);

        // ===== CADASTRAR E ALTERAR (MODAL) =====

        private async void BtnCadastrar_Click(object sender, RoutedEventArgs e) => await AbrirModal();

        private async void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is ServicosOutputDto servico)
                await AbrirModal(servico);
        }

        // SEM SERVIÇO = CADASTRO | COM SERVIÇO = ALTERAÇÃO
        private async Task AbrirModal(ServicosOutputDto? servico = null)
        {
            TxtMensagem.Visibility = Visibility.Collapsed;

            var modal = new ServicoModal(servicoService, servico) { Owner = Window.GetWindow(this) };

            if (modal.ShowDialog() != true)
                return;

            MostrarMensagem(modal.MensagemSucesso, erro: false);
            await CarregarServicos(paginaAtual);
        }

        // ===== EXCLUIR =====

        private async void BtnExcluir_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is not ServicosOutputDto servico)
                return;

            var confirmacao = MessageBox.Show($"DESEJA EXCLUIR O SERVIÇO \"{servico.Nome}\"?", "Confirmação",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirmacao != MessageBoxResult.Yes)
                return;

            try
            {
                var resposta = await servicoService.Delete(servico.Id);
                MostrarMensagem(resposta.Mensagem, erro: !resposta.Success);

                if (resposta.Success)
                    await CarregarServicos(paginaAtual);
            }
            catch (Exception)
            {
                MostrarMensagem("ERRO AO EXCLUIR O SERVIÇO. VERIFIQUE A CONEXÃO COM O BANCO", erro: true);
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