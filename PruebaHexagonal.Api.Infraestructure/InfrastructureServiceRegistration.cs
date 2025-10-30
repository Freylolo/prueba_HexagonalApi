using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PruebaHexagonal.Api.Application.Ports.Secundarios;
using PruebaHexagonal.Api.Infraestructure.Persistence.Repository;

namespace PruebaHexagonal.Api.Infraestructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices( this IServiceCollection services,IConfiguration configuration)
        {
            services.AddScoped<IArticuloAlmacenRepository,ArticuloAlmacenRepository>();
            services.AddScoped<IArticuloRepository, ArticuloRepository>();
            services.AddScoped<IAlmacenRepository, AlmacenRepository>();
            return services;
        }
    }
}
