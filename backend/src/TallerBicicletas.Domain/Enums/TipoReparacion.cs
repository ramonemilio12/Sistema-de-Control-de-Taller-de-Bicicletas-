namespace TallerBicicletas.Domain.Enums;

/// <summary>
/// Tipo de reparación. Define la subclase concreta que se debe instanciar.
/// </summary>
public enum TipoReparacion
{
    /// <summary>Mantenimiento programado (Revisión de rutina).</summary>
    Preventiva = 0,

    /// <summary>Corrección de una falla concreta (avería).</summary>
    Correctiva = 1
}
