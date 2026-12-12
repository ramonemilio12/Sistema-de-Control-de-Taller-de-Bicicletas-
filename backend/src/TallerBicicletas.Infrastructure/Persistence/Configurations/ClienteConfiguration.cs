using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TallerBicicletas.Domain.Entities;

namespace TallerBicicletas.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de <see cref="Cliente"/> (tabla CLIENTES, TPT) y su relación 1:N con bicicletas.</summary>
public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("CLIENTES");

        // Un cliente tiene muchas bicicletas. Se impide el borrado en cascada
        // para evitar eliminar bicicletas por accidente (se valida en la capa de aplicación).
        builder.HasMany(c => c.Bicicletas)
            .WithOne(b => b.Cliente)
            .HasForeignKey(b => b.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
