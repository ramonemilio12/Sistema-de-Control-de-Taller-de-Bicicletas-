using Microsoft.Extensions.DependencyInjection;
using TallerBicicletas.Application.Interfaces;
using TallerBicicletas.Application.Services;

namespace TallerBicicletas.Application;

/// <summary>
/// Registro de los servicios de la capa de aplicación en el contenedor de
/// dependencias. La API solo invoca <see cref="AddApplication"/>.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<ITecnicoService, TecnicoService>();
        services.AddScoped<IBicicletaService, BicicletaService>();
        services.AddScoped<IReparacionService, ReparacionService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
