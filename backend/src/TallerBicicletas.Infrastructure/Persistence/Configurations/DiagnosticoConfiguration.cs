using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TallerBicicletas.Domain.Entities;

namespace TallerBicicletas.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de <see cref="Diagnostico"/> (tabla DIAGNOSTICOS).</summary>
public class DiagnosticoConfiguration : IEntityTypeConfiguration<Diagnostico>
{
    public void Configure(EntityTypeBuilder<Diagnostico> builder)
    {
        builder.ToTable("DIAGNOSTICOS");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Descripcion).HasMaxLength(1000).IsRequired();
        builder.Property(d => d.Recomendaciones).HasMaxLength(1000);
        builder.Property(d => d.CostoEstimado).HasPrecision(18, 2);
        builder.Property(d => d.FechaDiagnostico).IsRequired();
    }
}
