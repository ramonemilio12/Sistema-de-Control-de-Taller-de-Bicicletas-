using TallerBicicletas.Domain.Exceptions;

namespace TallerBicicletas.Domain.Entities;

/// <summary>
/// Clase base abstracta para las personas del sistema (clientes y técnicos).
/// Aplica HERENCIA y ABSTRACCIÓN: agrupa los datos comunes y obliga a las
/// subclases a implementar <see cref="ObtenerResumen"/> (polimorfismo).
/// </summary>
public abstract class Persona
{
    /// <summary>Identificador generado por la base de datos.</summary>
    public int Id { get; protected set; }

    public string Nombre { get; protected set; } = string.Empty;

    public string Apellido { get; protected set; } = string.Empty;

    public string? Telefono { get; protected set; }

    public string? Email { get; protected set; }

    public string? Direccion { get; protected set; }

    public DateTime FechaRegistro { get; protected set; }

    /// <summary>Nombre completo calculado (propiedad de solo lectura).</summary>
    public string NombreCompleto => $"{Nombre} {Apellido}".Trim();

    /// <summary>
    /// Constructor protegido sin parámetros requerido por Entity Framework Core
    /// para materializar las entidades al leer de la base de datos.
    /// </summary>
    protected Persona()
    {
    }

    /// <summary>
    /// Constructor que inicializa y valida los datos obligatorios de la persona.
    /// </summary>
    protected Persona(string nombre, string apellido, string? telefono, string? email, string? direccion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(apellido))
            throw new DomainException("El apellido es obligatorio.");

        Nombre = nombre.Trim();
        Apellido = apellido.Trim();
        Telefono = telefono?.Trim();
        Email = email?.Trim();
        Direccion = direccion?.Trim();
        FechaRegistro = DateTime.Now;
    }

    /// <summary>
    /// Devuelve una descripción legible de la persona.
    /// Método abstracto: cada subclase aporta su propia versión (POLIMORFISMO).
    /// </summary>
    public abstract string ObtenerResumen();

    /// <summary>Actualiza los datos editables y comunes de la persona.</summary>
    public void ActualizarDatos(string nombre, string apellido, string? telefono, string? email, string? direccion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(apellido))
            throw new DomainException("El apellido es obligatorio.");

        Nombre = nombre.Trim();
        Apellido = apellido.Trim();
        Telefono = telefono?.Trim();
        Email = email?.Trim();
        Direccion = direccion?.Trim();
    }
}
