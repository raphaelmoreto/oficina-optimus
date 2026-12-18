using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OficinaOptimus.IoC;
using System.Windows;

namespace OficinaOptimus.Wpf
{
    // "System.Windows.Application" ESTÁ ESCRITO POR EXTENDO PORQUE NO PROJETO TEM A "OficinaOptimus.Application", E O C# FICA CONFUNDINDO COM O NOME
    public partial class App : System.Windows.Application
    {
        private readonly IHost _host;

        public App()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((ctx, services) =>
                {
                    services.ConfigurarDependencias(ctx.Configuration);
                    services.AddSingleton<MainWindow>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();
            _host.Services.GetRequiredService<MainWindow>().Show();
            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
            base.OnExit(e);
        }
    }
}
