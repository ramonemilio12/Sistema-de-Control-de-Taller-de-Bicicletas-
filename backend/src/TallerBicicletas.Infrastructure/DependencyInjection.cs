using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TallerBicicletas.Domain.Interfaces;
using TallerBicicletas.Infrastructure.Persistence;
using TallerBicicletas.Infrastructure.Repositories;

namespace TallerBicicletas.Infrastructure;

/// <summary>
/// Registro de la infraestructura (DbContext y repositorios) en el contenedor
/// de dependencias. La API solo invoca <see cref="AddInfrastructure"/>.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string cadenaConexion)
    {
        services.AddDbContext<TallerBicicletasDbContext>(options =>
            options.UseSqlServer(cadenaConexion));

        services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
        services.AddScoped<ITecnicoRepositorio, TecnicoRepositorio>();
        services.AddScoped<IBicicletaRepositorio, BicicletaRepositorio>();
        services.AddScoped<IReparacionRepositorio, ReparacionRepositorio>();

        return services;
    }
}
