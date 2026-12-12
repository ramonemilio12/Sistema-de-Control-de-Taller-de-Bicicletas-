using TallerBicicletas.Domain.Exceptions;

namespace TallerBicicletas.Domain.Entities;

/// <summary>
/// Técnico del taller. Hereda de <see cref="Persona"/>.
/// Solo los técnicos activos pueden recibir nuevas reparaciones.
/// </summary>
public class Tecnico : Persona
{
    public string Especialidad { get; private set; } = string.Empty;

    /// <summary>Indica si el técnico está disponible para nuevas órdenes.</summary>
    public bool Activo { get; private set; }

    /// <summary>Reparaciones asignadas a este técnico.</summary>
    public ICollection<Reparacion> Reparaciones { get; private set; } = new List<Reparacion>();

    /// <summary>Constructor requerido por Entity Framework Core.</summary>
    protected Tecnico()
    {
    }

    /// <summary>
    /// Crea un técnico validando nombre, apellido y especialidad (obligatorios).
    /// Todo técnico nuevo queda activo por defecto.
    /// </summary>
    public Tecnico(string nombre, string apellido, string especialidad,
        string? telefono = null, string? email = null, string? direccion = null)
        : base(nombre, apellido, telefono, email, direccion)
    {
        if (string.IsNullOrWhiteSpace(especialidad))
            throw new DomainException("La especialidad del técnico es obligatoria.");

        Especialidad = especialidad.Trim();
        Activo = true;
    }

    /// <summary>Descripción propia de un técnico (POLIMORFISMO).</summary>
    public override string ObtenerResumen()
        => $"Técnico #{Id}: {NombreCompleto} ({Especialidad}) — {(Activo ? "Activo" : "Inactivo")}";

    /// <summary>Cambia la especialidad del técnico.</summary>
    public void CambiarEspecialidad(string especialidad)
    {
        if (string.IsNullOrWhiteSpace(especialidad))
            throw new DomainException("La especialidad del técnico es obligatoria.");

        Especialidad = especialidad.Trim();
    }

    /// <summary>Marca al técnico como disponible.</summary>
    public void Activar() => Activo = true;

    /// <summary>Marca al técnico como no disponible para nuevas órdenes.</summary>
    public void Desactivar() => Activo = false;
}
