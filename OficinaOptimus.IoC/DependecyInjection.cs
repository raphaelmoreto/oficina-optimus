using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OficinaOptimus.Application.Interfaces.Services.Autenticacao;
using OficinaOptimus.Application.Interfaces.Services.Clientes;
using OficinaOptimus.Application.Interfaces.Services.OrdemServicos;
using OficinaOptimus.Application.Interfaces.Services.Servicos;
using OficinaOptimus.Application.Interfaces.Services.Veiculos;
using OficinaOptimus.Application.Services.Autenticacao;
using OficinaOptimus.Application.Services.Clientes;
using OficinaOptimus.Application.Services.OrdemServicos;
using OficinaOptimus.Application.Services.Servicos;
using OficinaOptimus.Application.Services.Veiculos;
using OficinaOptimus.Domain.Interfaces.Repositories.Clientes;
using OficinaOptimus.Domain.Interfaces.Repositories.OrdemServicos;
using OficinaOptimus.Domain.Interfaces.Repositories.Servicos;
using OficinaOptimus.Domain.Interfaces.Repositories.Usuarios;
using OficinaOptimus.Domain.Interfaces.Repositories.Veiculos;
using OficinaOptimus.Infrastructure.Connection;
using OficinaOptimus.Infrastructure.Interfaces;
using OficinaOptimus.Infrastructure.Repositories.Clientes;
using OficinaOptimus.Infrastructure.Repositories.OrdemServicos;
using OficinaOptimus.Infrastructure.Repositories.Servicos;
using OficinaOptimus.Infrastructure.Repositories.Usuarios;
using OficinaOptimus.Infrastructure.Repositories.Veiculos;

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
            services.AddTransient<IOrdemServicoService, OrdemServicoService>();
            services.AddTransient<IServicoService, ServicoService>();
            services.AddTransient<IVeiculoService, VeiculoService>();

            // INFRASTRUCTURE
            services.AddTransient<IDatabaseConnection, DatabaseConnection>();
            services.AddTransient<IClienteRepository, ClienteRepository>();
            services.AddTransient<IOrdemServicoRepository, OrdemServicoRepository>();
            services.AddTransient<IServicoRepository, ServicoRepository>();
            services.AddTransient<IUsuarioRepository, UsuarioRepository>();
            services.AddTransient<IVeiculoRepository, VeiculoRepository>();

            return services;
        }
    }
}
