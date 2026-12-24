using OficinaOptimus.Application.Dtos.OrdemServicos;
using OficinaOptimus.Application.Interfaces.Services.Clientes;
using OficinaOptimus.Application.Interfaces.Services.OrdemServicos;
using OficinaOptimus.Application.Interfaces.Services.Servicos;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace OficinaOptimus.Wpf.Views
{
    public partial class OrdemServicosView : UserControl
    {
        private readonly IOrdemServicoService ordemServicoService;

        // O MODAL PRECISA DELES PARA MONTAR AS LISTAS DE CLIENTES E DE SERVIÇOS
        private readonly IClienteService clienteService;
        private readonly IServicoService servicoService;

        // ESPERA O USUÁRIO PARAR DE DIGITAR ANTES DE PESQUISAR, PARA NÃO IR AO BANCO A CADA LETRA
        private readonly DispatcherTimer timerPesquisa = new() { Interval = TimeSpan.FromMilliseconds(400) };

        private int paginaAtual = 1;

        // NÚMERO DA ÚLTIMA BUSCA FEITA. SERVE PARA DESCARTAR UMA RESPOSTA ANTIGA QUE CHEGOU ATRASADA
        private int ultimaBusca;

        public OrdemServicosView(IOrdemServicoService ordemServicoService, IClienteService clienteService, IServicoService servicoService)
        {
            InitializeComponent();
            this.ordemServicoService = ordemServicoService;
            this.clienteService = clienteService;
            this.servicoService = servicoService;

            timerPesquisa.Tick += async (_, _) =>
            {
                timerPesquisa.Stop();

                // PESQUISA NOVA SEMPRE COMEÇA DA PÁGINA 1
                await CarregarOrdens(1);
            };

            Loaded += async (_, _) => await CarregarOrdens(1);
        }

        // ===== LISTA =====

        private async Task CarregarOrdens(int pagina)
        {
            var busca = ++ultimaBusca;

            try
            {
                var resultado = await ordemServicoService.GetPaginacao(TxtPesquisa.Text.Trim(), pagina);

                // ENQUANTO ESTA BUSCA RODAVA, COMEÇOU OUTRA MAIS NOVA: IGNORA ESTA
                if (busca != ultimaBusca)
                    return;

                paginaAtual = resultado.PaginaAtual;

                GridOrdens.ItemsSource = resultado.Itens.ToList();
                TxtTotal.Text = $"{resultado.TotalItens} ordem(ns) de serviço";
                Paginacao.Atualizar(resultado.PaginaAtual, resultado.TotalPaginas);
            }
            catch (Exception)
            {
                MostrarMensagem("NÃO FOI POSSÍVEL CARREGAR AS ORDENS DE SERVIÇO", erro: true);
            }
        }

        // CADA LETRA DIGITADA REINICIA A CONTAGEM DO TIMER
        private void TxtPesquisa_TextChanged(object sender, TextChangedEventArgs e)
        {
            timerPesquisa.Stop();
            timerPesquisa.Start();
        }

        private async void Paginacao_PaginaSelecionada(object? sender, int pagina) => await CarregarOrdens(pagina);

        // ===== CADASTRAR E ALTERAR (MODAL) =====

        private async void BtnCadastrar_Click(object sender, RoutedEventArgs e) => await AbrirModal();

        private async void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is OrdemServicosOutputDto ordem)
                await AbrirModal(ordem);
        }

        // SEM ORDEM = ABERTURA | COM ORDEM = ALTERAÇÃO
        private async Task AbrirModal(OrdemServicosOutputDto? ordem = null)
        {
            TxtMensagem.Visibility = Visibility.Collapsed;

            var modal = new OrdemServicoModal(ordemServicoService, clienteService, servicoService, ordem) { Owner = Window.GetWindow(this) };

            if (modal.ShowDialog() != true)
                return;

            MostrarMensagem(modal.MensagemSucesso, erro: false);
            await CarregarOrdens(paginaAtual);
        }

        // ===== CANCELAR ORDEM =====

        private async void BtnExcluir_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is not OrdemServicosOutputDto ordem)
                return;

            var confirmacao = MessageBox.Show($"DESEJA CANCELAR A ORDEM DE SERVIÇO Nº {ordem.Id}?", "Confirmação",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirmacao != MessageBoxResult.Yes)
                return;

            try
            {
                var resposta = await ordemServicoService.Delete(ordem.Id);
                MostrarMensagem(resposta.Mensagem, erro: !resposta.Success);

                if (resposta.Success)
                    await CarregarOrdens(paginaAtual);
            }
            catch (Exception)
            {
                MostrarMensagem("ERRO AO CANCELAR A ORDEM DE SERVIÇO. VERIFIQUE A CONEXÃO COM O BANCO", erro: true);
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