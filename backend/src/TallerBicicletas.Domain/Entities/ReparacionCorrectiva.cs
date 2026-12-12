using TallerBicicletas.Domain.Enums;

namespace TallerBicicletas.Domain.Entities;

/// <summary>
/// Reparación correctiva (corrección de una avería).
/// Implementa <see cref="Reparacion.CalcularCostoTotal"/>: si la reparación
/// está en garantía no se cobra la mano de obra, solo las piezas.
/// </summary>
public class ReparacionCorrectiva : Reparacion
{
    /// <summary>Indica si la reparación se cubre por garantía.</summary>
    public bool EsGarantia { get; private set; }

    /// <summary>Nivel de daño detectado.</summary>
    public SeveridadDanio Severidad { get; private set; }

    /// <summary>Constructor requerido por Entity Framework Core.</summary>
    protected ReparacionCorrectiva()
    {
    }

    public ReparacionCorrectiva(string numeroOrden, int bicicletaId, int tecnicoId,
        decimal manoDeObra, decimal costoPiezas,
        bool esGarantia = false, SeveridadDanio severidad = SeveridadDanio.Media)
        : base(numeroOrden, bicicletaId, tecnicoId, TipoReparacion.Correctiva, manoDeObra, costoPiezas)
    {
        EsGarantia = esGarantia;
        Severidad = severidad;
    }

    /// <summary>
    /// Costo total = mano de obra + piezas. Si está en garantía, la mano de
    /// obra no se cobra al cliente.
    /// </summary>
    public override decimal CalcularCostoTotal()
    {
        var total = CostoPiezas;

        if (!EsGarantia)
            total += ManoDeObra;

        return Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }
}
