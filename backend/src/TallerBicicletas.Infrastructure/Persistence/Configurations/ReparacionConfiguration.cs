using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Enums;

namespace TallerBicicletas.Infrastructure.Persistence.Configurations;

/// <summary>
/// Mapeo de la clase base abstracta <see cref="Reparacion"/> (tabla REPARACIONES).
/// Los subtipos van a tablas propias (TPT). Aquí se guardan los datos comunes,
/// los enums como texto legible y la relación 1:1 con el diagnóstico.
/// </summary>
public class ReparacionConfiguration : IEntityTypeConfiguration<Reparacion>
{
    public void Configure(EntityTypeBuilder<Reparacion> builder)
    {
        builder.ToTable("REPARACIONES");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.NumeroOrden).HasMaxLength(30).IsRequired();
        builder.HasIndex(r => r.NumeroOrden).IsUnique();

        // Los enums se guardan como texto para que la base sea legible.
        builder.Property(r => r.Tipo).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(r => r.Estado).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.Property(r => r.FechaRecepcion).IsRequired();
        builder.Property(r => r.ManoDeObra).HasPrecision(18, 2);
        builder.Property(r => r.CostoPiezas).HasPrecision(18, 2);

        // Propiedad calculada: no se guarda.
        builder.Ignore(r => r.EstaCerrada);

        // Relación uno a uno con el diagnóstico.
        builder.HasOne(r => r.Diagnostico)
            .WithOne()
            .HasForeignKey<Diagnostico>(d => d.ReparacionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
