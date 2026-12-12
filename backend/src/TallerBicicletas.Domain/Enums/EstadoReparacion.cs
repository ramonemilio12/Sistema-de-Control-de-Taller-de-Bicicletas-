namespace TallerBicicletas.Domain.Enums;

/// <summary>
/// Estados por los que pasa una orden de reparación.
/// El orden de los valores coincide con el flujo natural del taller.
/// </summary>
public enum EstadoReparacion
{
    /// <summary>La bicicleta fue recibida, aún sin diagnóstico.</summary>
    Recibida = 0,

    /// <summary>Se está realizando el diagnóstico técnico.</summary>
    EnDiagnostico = 1,

    /// <summary>La reparación está en ejecución.</summary>
    EnReparacion = 2,

    /// <summary>La reparación terminó y está lista para entregar.</summary>
    Lista = 3,

    /// <summary>La bicicleta fue entregada al cliente. Estado final.</summary>
    Entregada = 4,

    /// <summary>La orden fue cancelada. Estado final.</summary>
    Cancelada = 5
}
