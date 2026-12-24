using Microsoft.Extensions.DependencyInjection;
using OficinaOptimus.Wpf.Views;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace OficinaOptimus.Wpf
{
    public partial class MainWindow : Window
    {
        // O "IServiceProvider" É O PRÓPRIO DI. COM ELE A JANELA PEDE AS PÁGINAS (E AS PÁGINAS RECEBEM SEUS SERVICES)
        private readonly IServiceProvider serviceProvider;

        public MainWindow(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            this.serviceProvider = serviceProvider;

            var culturaBrasil = new CultureInfo("pt-BR");
            var dataHoje = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy", culturaBrasil);
            TxtDataHoje.Text = culturaBrasil.TextInfo.ToTitleCase(dataHoje);

            // AO ABRIR A JANELA, O ITEM "Início" JÁ VEM MARCADO. ISSO DISPARA O "MenuInicio_Checked" E MOSTRA A HOME
            Loaded += (_, _) => MenuInicio.IsChecked = true;
        }

        // ===== NAVEGAÇÃO =====

        // TROCA O CONTEÚDO DA DIREITA PELA PÁGINA ESCOLHIDA E ATUALIZA O TÍTULO DO CABEÇALHO
        private void Navegar(UserControl pagina, string titulo)
        {
            AreaConteudo.Content = pagina;
            TxtTituloPagina.Text = titulo;
        }

        // "GetRequiredService<T>()" PEDE AO DI UMA PÁGINA NOVA (ELAS ESTÃO REGISTRADAS COMO TRANSIENT NO "App.xaml.cs")
        private void MenuInicio_Checked(object sender, RoutedEventArgs e) => Navegar(serviceProvider.GetRequiredService<HomeView>(), "Início");

        // ToDo: TROCAR "CriarPaginaEmConstrucao" PELA PÁGINA DE VERDADE QUANDO ELA FOR CRIADA
        private void MenuClientes_Checked(object sender, RoutedEventArgs e) => Navegar(serviceProvider.GetRequiredService<ClientesView>(), "Clientes");

        private void MenuVeiculos_Checked(object sender, RoutedEventArgs e) => Navegar(serviceProvider.GetRequiredService<VeiculosView>(), "Veículos");

        private void MenuServicos_Checked(object sender, RoutedEventArgs e) => Navegar(CriarPaginaEmConstrucao("Serviços"), "Serviços");

        private void MenuOrdens_Checked(object sender, RoutedEventArgs e) => Navegar(CriarPaginaEmConstrucao("Ordens de Serviço"), "Ordens de Serviço");

        // PÁGINA PROVISÓRIA PARA OS ITENS DO MENU QUE AINDA NÃO TÊM TELA
        private static UserControl CriarPaginaEmConstrucao(string nomePagina)
        {
            return new UserControl
            {
                Content = new TextBlock
                {
                    Text = $"A TELA DE {nomePagina.ToUpper()} AINDA ESTÁ EM CONSTRUÇÃO",
                    FontSize = 16,
                    Opacity = 0.6,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
        }

        // ===== SAIR =====

        private void BtnSair_Click(object sender, RoutedEventArgs e)
        {
            var resposta = MessageBox.Show("DESEJA REALMENTE SAIR?", "Oficina Optimus", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (resposta != MessageBoxResult.Yes)
                return;

            // "Application.Current" É O "App" QUE ESTÁ RODANDO. CONVERTEMOS PARA "App" PARA CHAMAR O "Logout()" QUE CRIAMOS LÁ
            ((App)System.Windows.Application.Current).Logout();
        }
    }
}
