using System.Windows.Controls;

namespace OficinaOptimus.Wpf.Views
{
    public partial class HomeView : UserControl
    {
        // ToDo: QUANDO EXISTIREM OS SERVICES DE CLIENTE, VEÍCULO E ORDEM DE SERVIÇO, RECEBÊ-LOS AQUI NO CONSTRUTOR
        // (O DI ENTREGA, IGUAL FAZ COM A "LoginWindow") E PREENCHER OS CARTÕES:
        // TxtTotalClientes, TxtTotalVeiculos, TxtOsAndamento E TxtOsConcluidas
        public HomeView()
        {
            InitializeComponent();
        }
    }
}
