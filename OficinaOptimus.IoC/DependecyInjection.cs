using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OficinaOptimus.Application.Interfaces.Services.Cliente;
using OficinaOptimus.Application.Services.Cliente;
using OficinaOptimus.Domain.Interfaces.Repositories.Cliente;
using OficinaOptimus.Infrastructure.Connection;
using OficinaOptimus.Infrastructure.Interfaces;
using OficinaOptimus.Infrastructure.Repositories.Cliente;


namespace OficinaOptimus.IoC
{
    public static class DependecyInjection
    {
        public static IServiceCollection ConfigurarDependencias(this IServiceCollection services, IConfiguration configuration)
        {
            // SERVICES
            services.AddScoped<IClienteService, ClienteService>();

            // INFRASTRUCTURE
            services.AddScoped<IDatabaseConnection, DatabaseConnection>();
            services.AddScoped<IClienteRepository, ClienteRepository>();

            return services;
        }
    }
}
