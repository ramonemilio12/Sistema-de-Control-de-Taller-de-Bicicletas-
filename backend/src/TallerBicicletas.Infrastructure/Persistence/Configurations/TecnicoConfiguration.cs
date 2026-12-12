using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TallerBicicletas.Domain.Entities;

namespace TallerBicicletas.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de <see cref="Tecnico"/> (tabla TECNICOS, TPT) y su relación 1:N con reparaciones.</summary>
public class TecnicoConfiguration : IEntityTypeConfiguration<Tecnico>
{
    public void Configure(EntityTypeBuilder<Tecnico> builder)
    {
        builder.ToTable("TECNICOS");

        builder.Property(t => t.Especialidad).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Activo).IsRequired();

        builder.HasMany(t => t.Reparaciones)
            .WithOne(r => r.Tecnico)
            .HasForeignKey(r => r.TecnicoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
