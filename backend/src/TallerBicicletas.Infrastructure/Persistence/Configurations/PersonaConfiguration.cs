using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TallerBicicletas.Domain.Entities;

namespace TallerBicicletas.Infrastructure.Persistence.Configurations;

/// <summary>
/// Mapeo de la clase base <see cref="Persona"/> (tabla PERSONAS).
/// Al derivar Cliente y Tecnico a tablas propias se usa el patrón
/// table-per-type (TPT): la herencia del dominio se refleja en la base de datos.
/// </summary>
public class PersonaConfiguration : IEntityTypeConfiguration<Persona>
{
    public void Configure(EntityTypeBuilder<Persona> builder)
    {
        builder.ToTable("PERSONAS");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Apellido).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Telefono).HasMaxLength(20);
        builder.Property(p => p.Email).HasMaxLength(150);
        builder.Property(p => p.Direccion).HasMaxLength(250);
        builder.Property(p => p.FechaRegistro).IsRequired();

        // Propiedad calculada: no se guarda en la base de datos.
        builder.Ignore(p => p.NombreCompleto);
    }
}
