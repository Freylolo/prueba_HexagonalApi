using Microsoft.Extensions.DependencyInjection;
using PruebaHexagonal.Api.Application.Ports.Primarios;
using PruebaHexagonal.Api.Application.Services;


namespace PruebaHexagonal.Api.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
           // services.AddScoped<IAlmacenService, AlmacenService>();
            services.AddScoped<IArticuloAlmacenService, ArticuloAlmacenService>();
         //   services.AddScoped<IArticuloService, ArticuloService>();
            return services;
        }
    }
}
