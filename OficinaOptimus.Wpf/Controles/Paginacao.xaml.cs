using System.Windows;
using System.Windows.Controls;

namespace OficinaOptimus.Wpf.Controles
{
    public partial class Paginacao : UserControl
    {
        // QUANTOS NÚMEROS APARECEM DE UMA VEZ: < 1 2 3 ... >
        private const int NumerosVisiveis = 3;

        // AVISA A TELA QUE O USUÁRIO ESCOLHEU UMA PÁGINA (O "int" É O NÚMERO DELA)
        public event EventHandler<int>? PaginaSelecionada;

        public Paginacao() => InitializeComponent();

        // REDESENHA OS BOTÕES. A TELA CHAMA ESTE MÉTODO SEMPRE QUE CARREGA UMA PÁGINA
        public void Atualizar(int paginaAtual, int totalPaginas)
        {
            PainelBotoes.Children.Clear();

            // COM UMA PÁGINA SÓ, NÃO HÁ O QUE NAVEGAR
            Visibility = totalPaginas > 1 ? Visibility.Visible : Visibility.Collapsed;

            // DEIXA A PÁGINA ATUAL NO MEIO, SEM PASSAR DA PRIMEIRA NEM DA ÚLTIMA
            var primeira = Math.Max(1, Math.Min(paginaAtual - 1, totalPaginas - NumerosVisiveis + 1));
            var ultima = Math.Min(totalPaginas, primeira + NumerosVisiveis - 1);

            AdicionarBotao("<", paginaAtual - 1, habilitado: paginaAtual > 1);

            if (primeira > 1)
                AdicionarReticencias();

            for (var pagina = primeira; pagina <= ultima; pagina++)
                AdicionarBotao(pagina.ToString(), pagina, atual: pagina == paginaAtual);

            if (ultima < totalPaginas)
                AdicionarReticencias();

            AdicionarBotao(">", paginaAtual + 1, habilitado: paginaAtual < totalPaginas);
        }

        private void AdicionarBotao(string texto, int pagina, bool habilitado = true, bool atual = false)
        {
            var botao = new Button
            {
                Content = texto,
                IsEnabled = habilitado,
                Style = (Style)FindResource(atual ? "BotaoPaginaAtual" : "BotaoPagina")
            };

            // CLICAR NA PÁGINA EM QUE JÁ ESTAMOS NÃO FAZ NADA
            if (!atual)
                botao.Click += (_, _) => PaginaSelecionada?.Invoke(this, pagina);

            PainelBotoes.Children.Add(botao);
        }

        private void AdicionarReticencias()
        {
            PainelBotoes.Children.Add(new TextBlock
            {
                Text = "...",
                Margin = new Thickness(6, 0, 6, 0),
                VerticalAlignment = VerticalAlignment.Center
            });
        }
    }
}