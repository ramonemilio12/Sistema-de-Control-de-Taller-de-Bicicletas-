using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TallerBicicletas.Domain.Entities;

namespace TallerBicicletas.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de <see cref="ReparacionPreventiva"/> (tabla REPARACIONES_PREVENTIVAS, TPT).</summary>
public class ReparacionPreventivaConfiguration : IEntityTypeConfiguration<ReparacionPreventiva>
{
    public void Configure(EntityTypeBuilder<ReparacionPreventiva> builder)
    {
        builder.ToTable("REPARACIONES_PREVENTIVAS");

        builder.Property(r => r.RevisionCompleta).IsRequired();
        builder.Property(r => r.ProximoMantenimiento);
    }
}
