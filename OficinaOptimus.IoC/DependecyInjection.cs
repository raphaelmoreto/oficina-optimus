using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OficinaOptimus.Application.Interfaces.Services.Autenticacao;
using OficinaOptimus.Application.Interfaces.Services.Cliente;
using OficinaOptimus.Application.Services.Autenticacao;
using OficinaOptimus.Application.Services.Cliente;
using OficinaOptimus.Domain.Interfaces.Repositories.Cliente;
using OficinaOptimus.Domain.Interfaces.Repositories.Usuario;
using OficinaOptimus.Infrastructure.Connection;
using OficinaOptimus.Infrastructure.Interfaces;
using OficinaOptimus.Infrastructure.Repositories.Cliente;
using OficinaOptimus.Infrastructure.Repositories.Usuario;

namespace OficinaOptimus.IoC
{
    public static class DependecyInjection
    {
        public static IServiceCollection ConfigurarDependencias(this IServiceCollection services, IConfiguration configuration)
        {
            // TROQUEI "AddScoped"  POR "AddTransient" EM TODOS. "Scoped" SIGNIFICA "UMA INSTÂNCIA POR ESCOPO", E ESCOPO É ALGO QUE EXISTE NUMA API WEB: CADA REQUISIÇÃO É UM ESCOPO. NO WPF NINGUÉM CRIA ESCOPO. EM ALGUNS MODOS, O .NET RECLAMA QUANDO UMA JANELA PEDE UM SERVIÇO "Scoped". "Transient" (UMA NOVA INSTÂNCIA A CADA PEDIDO) É O MAIS SEGURO

            // SERVICES
            services.AddTransient<IAutenticacaoService, AutenticacaoService>();
            services.AddTransient<IClienteService, ClienteService>();

            // INFRASTRUCTURE
            services.AddTransient<IDatabaseConnection, DatabaseConnection>();
            services.AddTransient<IClienteRepository, ClienteRepository>();
            services.AddTransient<IUsuarioRepository, UsuarioRepository>();

            return services;
        }
    }
}
