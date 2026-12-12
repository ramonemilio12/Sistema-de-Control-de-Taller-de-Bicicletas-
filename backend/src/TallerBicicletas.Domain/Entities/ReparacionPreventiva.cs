namespace TallerBicicletas.Domain.Entities;

/// <summary>
/// Reparación preventiva (mantenimiento programado).
/// Implementa <see cref="Reparacion.CalcularCostoTotal"/>: si la orden incluye
/// la revisión completa se aplica un 10 % de descuento sobre la mano de obra
/// (paquete de mantenimiento completo).
/// </summary>
public class ReparacionPreventiva : Reparacion
{
    /// <summary>Porcentaje de descuento sobre mano de obra cuando se hace revisión completa.</summary>
    public const decimal DescuentoRevisionCompleta = 0.10m;

    public bool RevisionCompleta { get; private set; }

    /// <summary>Fecha sugerida para el próximo mantenimiento.</summary>
    public DateTime? ProximoMantenimiento { get; private set; }

    /// <summary>Constructor requerido por Entity Framework Core.</summary>
    protected ReparacionPreventiva()
    {
    }

    public ReparacionPreventiva(string numeroOrden, int bicicletaId, int tecnicoId,
        decimal manoDeObra, decimal costoPiezas,
        bool revisionCompleta = true, DateTime? proximoMantenimiento = null)
        : base(numeroOrden, bicicletaId, tecnicoId, Enums.TipoReparacion.Preventiva, manoDeObra, costoPiezas)
    {
        RevisionCompleta = revisionCompleta;
        ProximoMantenimiento = proximoMantenimiento;
    }

    /// <summary>
    /// Costo total = mano de obra + piezas, con descuento del 10 % sobre la
    /// mano de obra si se realizó revisión completa.
    /// </summary>
    public override decimal CalcularCostoTotal()
    {
        var total = ManoDeObra + CostoPiezas;

        if (RevisionCompleta)
            total -= ManoDeObra * DescuentoRevisionCompleta;

        return Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }
}
