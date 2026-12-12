using TallerBicicletas.Domain.Enums;
using TallerBicicletas.Domain.Exceptions;

namespace TallerBicicletas.Domain.Entities;

/// <summary>
/// Clase base abstracta de las órdenes de reparación.
/// Aplica ABSTRACCIÓN (define el contrato <see cref="CalcularCostoTotal"/>),
/// HERENCIA (la heredan <see cref="ReparacionPreventiva"/> y
/// <see cref="ReparacionCorrectiva"/>) y POLIMORFISMO (cada subclase calcula
/// el costo de forma distinta). También concentra las reglas del ciclo de vida
/// (transiciones de estado permitidas).
/// </summary>
public abstract class Reparacion
{
    /// <summary>Transiciones de estado permitidas. Refleja la regla de negocio RN-06.</summary>
    private static readonly IReadOnlyDictionary<EstadoReparacion, EstadoReparacion[]> TransicionesPermitidas =
        new Dictionary<EstadoReparacion, EstadoReparacion[]>
        {
            [EstadoReparacion.Recibida] = new[] { EstadoReparacion.EnDiagnostico, EstadoReparacion.Cancelada },
            [EstadoReparacion.EnDiagnostico] = new[] { EstadoReparacion.EnReparacion, EstadoReparacion.Cancelada },
            [EstadoReparacion.EnReparacion] = new[] { EstadoReparacion.Lista, EstadoReparacion.Cancelada },
            [EstadoReparacion.Lista] = new[] { EstadoReparacion.Entregada },
            [EstadoReparacion.Entregada] = Array.Empty<EstadoReparacion>(),
            [EstadoReparacion.Cancelada] = Array.Empty<EstadoReparacion>()
        };

    public int Id { get; private set; }

    /// <summary>Número de orden legible y único (por ejemplo REP-2026-0001).</summary>
    public string NumeroOrden { get; private set; } = string.Empty;

    public int BicicletaId { get; private set; }

    public Bicicleta? Bicicleta { get; private set; }

    public int TecnicoId { get; private set; }

    public Tecnico? Tecnico { get; private set; }

    /// <summary>Tipo de reparación derivado de la subclase concreta.</summary>
    public TipoReparacion Tipo { get; private set; }

    public EstadoReparacion Estado { get; private set; }

    public DateTime FechaRecepcion { get; private set; }

    public DateTime? FechaEntrega { get; private set; }

    /// <summary>Costo de mano de obra en RD$.</summary>
    public decimal ManoDeObra { get; private set; }

    /// <summary>Costo de piezas/repuestos en RD$.</summary>
    public decimal CostoPiezas { get; private set; }

    /// <summary>Diagnóstico asociado (relación 1:1, opcional).</summary>
    public Diagnostico? Diagnostico { get; private set; }

    /// <summary>Indica si la orden ya está cerrada (Entregada o Cancelada).</summary>
    public bool EstaCerrada => Estado is EstadoReparacion.Entregada or EstadoReparacion.Cancelada;

    /// <summary>Constructor requerido por Entity Framework Core.</summary>
    protected Reparacion()
    {
    }

    /// <summary>
    /// Inicializa una orden validando número de orden, referencias y costos.
    /// Toda orden nace en estado <see cref="EstadoReparacion.Recibida"/>.
    /// </summary>
    protected Reparacion(string numeroOrden, int bicicletaId, int tecnicoId, TipoReparacion tipo,
        decimal manoDeObra, decimal costoPiezas)
    {
        if (string.IsNullOrWhiteSpace(numeroOrden))
            throw new DomainException("El número de orden es obligatorio.");
        if (bicicletaId <= 0)
            throw new DomainException("La reparación debe estar asociada a una bicicleta válida.");
        if (tecnicoId <= 0)
            throw new DomainException("La reparación debe tener un técnico asignado.");

        ValidarMonto(manoDeObra, "La mano de obra");
        ValidarMonto(costoPiezas, "El costo de piezas");

        NumeroOrden = numeroOrden.Trim();
        BicicletaId = bicicletaId;
        TecnicoId = tecnicoId;
        Tipo = tipo;
        ManoDeObra = manoDeObra;
        CostoPiezas = costoPiezas;
        Estado = EstadoReparacion.Recibida;
        FechaRecepcion = DateTime.Now;
    }

    /// <summary>
    /// Calcula el costo total de la reparación.
    /// Método abstracto implementado por cada subclase (POLIMORFISMO).
    /// </summary>
    public abstract decimal CalcularCostoTotal();

    /// <summary>
    /// Sobrecarga del cálculo del costo aplicando un descuento porcentual.
    /// <paramref name="descuento"/> se expresa como fracción entre 0 y 1
    /// (0 % a 100 %). Reutiliza <see cref="CalcularCostoTotal()"/>.
    /// </summary>
    public decimal CalcularCostoTotal(decimal descuento)
    {
        if (descuento < 0m || descuento > 1m)
            throw new DomainException("El descuento debe estar entre 0 y 1 (0 % y 100 %).");

        var total = CalcularCostoTotal() * (1m - descuento);
        return Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Indica si se permite pasar al estado indicado.</summary>
    public bool PuedeTransicionarA(EstadoReparacion nuevoEstado)
        => TransicionesPermitidas[Estado].Contains(nuevoEstado);

    /// <summary>
    /// Cambia el estado de la orden validando la transición (RN-06).
    /// Al pasar a Entregada fija automáticamente la fecha de entrega (RN-09).
    /// </summary>
    public void CambiarEstado(EstadoReparacion nuevoEstado)
    {
        if (nuevoEstado == Estado)
            return;

        if (!PuedeTransicionarA(nuevoEstado))
            throw new DomainException(
                $"No se puede cambiar el estado de '{Estado}' a '{nuevoEstado}'.");

        Estado = nuevoEstado;

        if (nuevoEstado == EstadoReparacion.Entregada)
            FechaEntrega = DateTime.Now;
    }

    /// <summary>
    /// Registra o actualiza los costos de la orden (RN-08: no se permite en
    /// órdenes cerradas).
    /// </summary>
    public void RegistrarCostos(decimal manoDeObra, decimal costoPiezas)
    {
        if (EstaCerrada)
            throw new DomainException("No se pueden modificar los costos de una reparación entregada o cancelada.");

        ValidarMonto(manoDeObra, "La mano de obra");
        ValidarMonto(costoPiezas, "El costo de piezas");

        ManoDeObra = manoDeObra;
        CostoPiezas = costoPiezas;
    }

    /// <summary>
    /// Registra o actualiza el diagnóstico de la orden (RN-08: no se permite en
    /// órdenes cerradas). Si la orden estaba "Recibida", avanza a "EnDiagnostico".
    /// </summary>
    public void RegistrarDiagnostico(string descripcion, string? recomendaciones, decimal costoEstimado)
    {
        if (EstaCerrada)
            throw new DomainException("No se puede registrar un diagnóstico en una reparación entregada o cancelada.");

        if (Diagnostico is null)
            Diagnostico = new Diagnostico(Id, descripcion, recomendaciones, costoEstimado);
        else
            Diagnostico.Actualizar(descripcion, recomendaciones, costoEstimado);

        if (Estado == EstadoReparacion.Recibida)
            CambiarEstado(EstadoReparacion.EnDiagnostico);
    }

    /// <summary>Reasigna el técnico responsable de la orden.</summary>
    public void AsignarTecnico(int tecnicoId)
    {
        if (tecnicoId <= 0)
            throw new DomainException("Debe indicar un técnico válido.");

        TecnicoId = tecnicoId;
    }

    private static void ValidarMonto(decimal monto, string campo)
    {
        if (monto < 0m)
            throw new DomainException($"{campo} no puede ser negativa.");
    }
}
