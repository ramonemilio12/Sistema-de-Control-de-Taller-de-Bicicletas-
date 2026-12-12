using Microsoft.EntityFrameworkCore;
using TallerBicicletas.Domain.Entities;

namespace TallerBicicletas.Infrastructure.Persistence;

/// <summary>
/// Contexto de Entity Framework Core del taller.
/// El mapeo de cada entidad se define en clases de configuración
/// (<see cref="Microsoft.EntityFrameworkCore.IEntityTypeConfiguration{T}"/>)
/// para mantener separadas las reglas de persistencia del dominio.
/// </summary>
public class TallerBicicletasDbContext : DbContext
{
    public TallerBicicletasDbContext(DbContextOptions<TallerBicicletasDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();

    public DbSet<Tecnico> Tecnicos => Set<Tecnico>();

    public DbSet<Bicicleta> Bicicletas => Set<Bicicleta>();

    public DbSet<Reparacion> Reparaciones => Set<Reparacion>();

    public DbSet<Diagnostico> Diagnosticos => Set<Diagnostico>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica todas las clases IEntityTypeConfiguration de este ensamblado.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TallerBicicletasDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
