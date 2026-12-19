using OficinaOptimus.Application.Dtos.Usuarios;
using OficinaOptimus.Application.Interfaces.Services.Autenticacao;
using OficinaOptimus.Application.Services.Autenticacao;
using System.Windows;
using System.Windows.Input;

namespace OficinaOptimus.Wpf.Views
{
    public partial class LoginWindow : Window
    {
        private readonly IAutenticacaoService autenticacaoService;

        // O DI CRIA A JANELA E JÁ ENTREGA O SERVICE (POR ISSO A JANELA ESTÁ REGISTRADA NO "App.xaml.cs")
        public LoginWindow(IAutenticacaoService autenticacaoService)
        {
            InitializeComponent();
            this.autenticacaoService = autenticacaoService;

            // QUANDO A JANELA ABRIR, O CURSOR JÁ VAI PARA O CAMPO "USUÁRIO"
            Loaded += (_, _) => TxtUsuario.Focus();
        }

        // COMO REMOVEMOS A BARRA DO WINDOWS, ISSO PERMITE ARRASTAR A JANELA CLICANDO NELA
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) => DragMove();

        private void BtnFechar_Click(object sender, RoutedEventArgs e) => Close();

        // "async void" SÓ É ACEITÁVEL EM EVENTOS (COMO CLICK). NO RESTO, USE "async Task"
        private async void BtnEntrar_Click(object sender, RoutedEventArgs e)
        {
            TxtErro.Visibility = Visibility.Collapsed;

            // DESATIVA O BOTÃO ENQUANTO CONSULTA O BANCO, PARA EVITAR CLIQUE DUPLO
            BtnEntrar.IsEnabled = false;
            BtnEntrar.Content = "ENTRANDO...";

            try
            {
                var resposta = await  this.autenticacaoService.Autenticar(new LoginDto(TxtUsuario.Text, TxtSenha.Password));

                if (resposta.Success)
                {
                    // "DialogResult = true" FECHA A JANELA E AVISA O "App" QUE O LOGIN DEU CERTO
                    DialogResult = true;
                    return;
                }

                MostrarErro(resposta.Mensagem);
                TxtSenha.Clear();
                TxtSenha.Focus();
            }
            catch (Exception)
            {
                // EX: BANCO DESLIGADO OU STRING DE CONEXÃO ERRADA
                MostrarErro("NÃO FOI POSSÍVEL CONECTAR AO BANCO DE DADOS");
            }
            finally
            {
                // "finally" SEMPRE EXECUTA, DANDO CERTO OU ERRADO
                BtnEntrar.IsEnabled = true;
                BtnEntrar.Content = "ENTRAR";
            }
        }

        private void MostrarErro(string mensagem)
        {
            TxtErro.Text = mensagem;
            TxtErro.Visibility = Visibility.Visible;
        }
    }
}