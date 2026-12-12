using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TallerBicicletas.Infrastructure.Persistence;

/// <summary>
/// Fábrica usada por las herramientas de Entity Framework Core
/// (<c>dotnet ef migrations add</c> / <c>dotnet ef database update</c>).
/// La cadena de conexión se toma de una variable de entorno para no guardar
/// credenciales en el repositorio.
/// </summary>
public class TallerBicicletasDbContextFactory : IDesignTimeDbContextFactory<TallerBicicletasDbContext>
{
    public TallerBicicletasDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("TALLER_DB_CONNECTION")
            ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Server=localhost;Database=SistemaTallerBicicletas;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";

        var options = new DbContextOptionsBuilder<TallerBicicletasDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new TallerBicicletasDbContext(options);
    }
}
