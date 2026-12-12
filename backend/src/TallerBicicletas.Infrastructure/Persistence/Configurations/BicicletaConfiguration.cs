using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TallerBicicletas.Domain.Entities;

namespace TallerBicicletas.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de <see cref="Bicicleta"/> (tabla BICICLETAS) y sus relaciones.</summary>
public class BicicletaConfiguration : IEntityTypeConfiguration<Bicicleta>
{
    public void Configure(EntityTypeBuilder<Bicicleta> builder)
    {
        builder.ToTable("BICICLETAS");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Marca).HasMaxLength(50).IsRequired();
        builder.Property(b => b.Modelo).HasMaxLength(50).IsRequired();
        builder.Property(b => b.Color).HasMaxLength(20);
        builder.Property(b => b.NumeroSerie).HasMaxLength(50).IsRequired();
        builder.Property(b => b.Descripcion).HasMaxLength(500);
        builder.Property(b => b.FechaIngreso).IsRequired();

        // El número de serie identifica físicamente la bicicleta: debe ser único (RN-04).
        builder.HasIndex(b => b.NumeroSerie).IsUnique();

        builder.HasOne(b => b.Cliente)
            .WithMany(c => c.Bicicletas)
            .HasForeignKey(b => b.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(b => b.Reparaciones)
            .WithOne(r => r.Bicicleta)
            .HasForeignKey(r => r.BicicletaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
