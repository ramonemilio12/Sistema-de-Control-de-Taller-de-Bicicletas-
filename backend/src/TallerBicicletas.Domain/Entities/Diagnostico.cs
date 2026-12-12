using TallerBicicletas.Domain.Exceptions;

namespace TallerBicicletas.Domain.Entities;

/// <summary>
/// Diagnóstico técnico de una reparación. Tiene una relación 1:1 con la orden
/// (<see cref="Reparacion"/>) y se crea a través de
/// <see cref="Reparacion.RegistrarDiagnostico"/>.
/// </summary>
public class Diagnostico
{
    public int Id { get; private set; }

    public int ReparacionId { get; private set; }

    public string Descripcion { get; private set; } = string.Empty;

    public string? Recomendaciones { get; private set; }

    /// <summary>Costo estimado del trabajo, en RD$.</summary>
    public decimal CostoEstimado { get; private set; }

    public DateTime FechaDiagnostico { get; private set; }

    /// <summary>Constructor requerido por Entity Framework Core.</summary>
    protected Diagnostico()
    {
    }

    /// <summary>
    /// Crea un diagnóstico validando la descripción y el costo estimado.
    /// </summary>
    public Diagnostico(int reparacionId, string descripcion, string? recomendaciones, decimal costoEstimado)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new DomainException("La descripción del diagnóstico es obligatoria.");
        if (costoEstimado < 0m)
            throw new DomainException("El costo estimado no puede ser negativo.");

        ReparacionId = reparacionId;
        Descripcion = descripcion.Trim();
        Recomendaciones = recomendaciones?.Trim();
        CostoEstimado = costoEstimado;
        FechaDiagnostico = DateTime.Now;
    }

    /// <summary>
    /// Actualiza los datos del diagnóstico existente (mientras la orden no esté
    /// cerrada). Conserva la relación 1:1 con la reparación.
    /// </summary>
    public void Actualizar(string descripcion, string? recomendaciones, decimal costoEstimado)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new DomainException("La descripción del diagnóstico es obligatoria.");
        if (costoEstimado < 0m)
            throw new DomainException("El costo estimado no puede ser negativo.");

        Descripcion = descripcion.Trim();
        Recomendaciones = recomendaciones?.Trim();
        CostoEstimado = costoEstimado;
        FechaDiagnostico = DateTime.Now;
    }
}
