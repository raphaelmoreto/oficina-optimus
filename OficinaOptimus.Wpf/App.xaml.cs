using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OficinaOptimus.IoC;
using OficinaOptimus.Wpf.Views;
using System.Windows;

namespace OficinaOptimus.Wpf
{
    // "System.Windows.Application" ESTÁ ESCRITO POR EXTENDO PORQUE NO PROJETO TEM A "OficinaOptimus.Application", E O C# FICA CONFUNDINDO COM O NOME

    // "partial" SIGNIFICA QUE A CLASSE ESTÁ DIVIDIDA EM DOIS ARQUIVOS. "App.xaml" É UM LADO (VISUAL E CONFIGURAÇÕES) E O "App.xaml.cs" É O OUTRO (CÓDIGO)
    public partial class App : System.Windows.Application
    {
        /// <summary>
        /// O "Host" É UMA INTERFACE QUE REPRESENTA O AMBIENTE DE EXECULÇÃO DA APLICAÇÃO.
        /// PENSE NELE COMO UM GERENTE RESPONSÁVEL POR:
        /// • INICIALIZAR A APLICAÇÃO
        /// • DISPONIBILIZAR OS SERVIÇOS REGISTRADOS NO DI
        /// • GERENCIAR O CICLO DE VIDA DA APLICAÇÃO
        /// • INICIAR E ENCERRAR SERVIÇOS
        /// • GERENCIAR CONFIGURAÇÕES E LOGS
        /// </summary>
        private readonly IHost _host;

        public App()
        {
            // O MÉTODO "ConfigureServices()" RECEBE UMA FUNÇÃO QUE POSSUI DOIS PARAMETROS:
            // (Action<HostBuilderContext, IServiceCollection>)
            // • contexto = HostBuilderContext --> FORNECE INFORMAÇÕES E CONFIGURAÇÕES DO "Host". É COMO UMA PASTA DE DOCUMENTOS QUE PERMITE ACESSAR AS CONFIGURAÇÕES DA APLICAÇÃO, COMO AQUELAS PRESENTES NO "appsettings.json"
            // • dependencias = IServiceCollectoin --> É A COLEÇÃO DE SERVIÇOS QUE PERMITE REGISTRAR DEPENDÊNCIAS NO DI

            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((contexto, dependencias) =>
                {
                    dependencias.ConfigurarDependencias(contexto.Configuration);
                    // JANELAS
                    // "MainWindow" PASSOU A SER TRANSIENT: AO FAZER LOGOUT ELA É FECHADA, E NO PRÓXIMO LOGIN PRECISAMOS DE UMA NOVA
                    dependencias.AddTransient<MainWindow>();
                    dependencias.AddTransient<LoginWindow>(); // TRANSIENT: UMA JANELA FECHADA NÃO PODE SER REABERTA, ENTÃO SEMPRE CRIAMOS UMA NOVA

                    // PÁGINAS (APARECEM DENTRO DA "MainWindow", NA ÁREA DE CONTEÚDO)
                    dependencias.AddTransient<HomeView>();
                    dependencias.AddTransient<ClientesView>();
                    dependencias.AddTransient<VeiculosView>();
                    dependencias.AddTransient<ServicosView>();
                    dependencias.AddTransient<OrdemServicosView>();
                })
                .Build();
        }

        // "OnStartup" É O METODO CHAMADO DURANTE A INICIALIZAÇÃO DA APLICAÇÃO
        // "StartupEventArgs e" CONTÉM INFORMAÇÕES SOBRE O EVENTO DE INICIALIZAÇÃO
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // SOLICITAMOS QUE O "Host" INICIE SUA OPERAÇÃO
            await _host.StartAsync();

            // POR PADRÃO, O WPF ENCERRA O APP QUANDO A ÚLTIMA JANELA FECHA.
            // SEM ESTA LINHA, AO FECHAR O LOGIN (ANTES DA PRINCIPAL ABRIR) O APP SERIA ENCERRADO
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            AbrirLogin();
        }

        // FOI SEPARADO EM UM MÉTODO PRÓPRIO PORQUE É USADO EM DOIS MOMENTOS: AO INICIAR O APP E AO FAZER LOGOUT
        private void AbrirLogin()
        {
            // "GetRequiredService<LoginWindow>()" SOLICITA AO DI UMA INSTÂNCIA DE "LoginWindow". NA LINHA 37 FIZEMOS: "dependencias.AddTransient<LoginWindow>()". JUSTAMENTE POR ISSO QUE O DI SABE COMO FORNECER ESSA CLASSE
            var login = _host.Services.GetRequiredService<LoginWindow>();

            // "ShowDialog()" ESPERA A JANELA FECHAR E DEVOLVE O "DialogResult"
            if (login.ShowDialog() == true)
            {
                var janelaPrincipal = _host.Services.GetRequiredService<MainWindow>();

                // AQUI "MainWindow" É A PROPRIEDADE DO "Application" (QUAL É A JANELA PRINCIPAL), NÃO A CLASSE
                MainWindow = janelaPrincipal;
                ShutdownMode = ShutdownMode.OnMainWindowClose;
                janelaPrincipal.Show();
            }
            else
            {
                // USUÁRIO FECHOU O LOGIN SEM ENTRAR
                Shutdown();
            }
        }

        // CHAMADO PELO BOTÃO "Sair" DA "MainWindow": FECHA A JANELA PRINCIPAL E VOLTA PARA O LOGIN
        public void Logout()
        {
            // SEM ESTA LINHA, FECHAR A JANELA PRINCIPAL ENCERRARIA O APP (POR CAUSA DO "OnMainWindowClose")
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            MainWindow?.Close();

            AbrirLogin();
        }

        // "OnExit" É O MÉTODO DE ENCERRAMENTO DA APLICAÇÃO
        // "ExitEventArgs e" CONTÉM INFORMAÇÕES SOBRE O EVENTO DE ENCERRAMENTO
        protected override async void OnExit(ExitEventArgs e)
        {
            // SOLICITA O ENCERRAMENTO DOS SERVIÇOS HOSPEDADOS
            await _host.StopAsync();

            // REALIZA A LIMPEZA DOS RECURSOS DESCARTÁVEIS ASSOCIADOS AO "Host" E AOS SERVIÇOS QUE ELE GERENCIA
            _host.Dispose();

            base.OnExit(e);
        }
    }
}
