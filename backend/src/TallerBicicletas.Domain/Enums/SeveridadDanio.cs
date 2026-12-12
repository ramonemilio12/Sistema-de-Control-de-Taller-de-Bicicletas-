namespace TallerBicicletas.Domain.Enums;

/// <summary>
/// Nivel de daño detectado en una reparación correctiva.
/// </summary>
public enum SeveridadDanio
{
    /// <summary>Desgaste o falla leve.</summary>
    Baja = 0,

    /// <summary>Falla moderada que afecta el uso normal.</summary>
    Media = 1,

    /// <summary>Falla grave que impide el uso seguro de la bicicleta.</summary>
    Alta = 2
}
