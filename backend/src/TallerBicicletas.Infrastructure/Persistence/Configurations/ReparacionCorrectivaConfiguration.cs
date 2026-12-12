using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TallerBicicletas.Domain.Entities;

namespace TallerBicicletas.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de <see cref="ReparacionCorrectiva"/> (tabla REPARACIONES_CORRECTIVAS, TPT).</summary>
public class ReparacionCorrectivaConfiguration : IEntityTypeConfiguration<ReparacionCorrectiva>
{
    public void Configure(EntityTypeBuilder<ReparacionCorrectiva> builder)
    {
        builder.ToTable("REPARACIONES_CORRECTIVAS");

        builder.Property(r => r.EsGarantia).IsRequired();
        builder.Property(r => r.Severidad).HasConversion<string>().HasMaxLength(10).IsRequired();
    }
}
