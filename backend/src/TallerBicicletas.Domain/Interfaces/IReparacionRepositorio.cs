using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Enums;

namespace TallerBicicletas.Domain.Interfaces;

/// <summary>Repositorio de órdenes de reparación (incluye diagnósticos).</summary>
public interface IReparacionRepositorio : IRepositorio<Reparacion>
{
    /// <summary>Obtiene el historial de reparaciones de una bicicleta.</summary>
    Task<IReadOnlyList<Reparacion>> ObtenerPorBicicletaAsync(int bicicletaId);

    /// <summary>
    /// Filtra reparaciones por cliente, estado, técnico y rango de fechas.
    /// Cualquier parámetro nulo no se aplica como filtro.
    /// </summary>
    Task<IReadOnlyList<Reparacion>> FiltrarAsync(
        int? clienteId,
        EstadoReparacion? estado,
        int? tecnicoId,
        DateTime? desde,
        DateTime? hasta);

    /// <summary>
    /// Devuelve el siguiente número secuencial de orden para el año indicado.
    /// Se usa para generar un <c>NumeroOrden</c> único (por ejemplo REP-2026-0007).
    /// </summary>
    Task<int> ObtenerSiguienteSecuenciaOrdenAsync(int anio);

    /// <summary>Reparaciones activas (no Entregada ni Cancelada).</summary>
    Task<IReadOnlyList<Reparacion>> ObtenerActivasAsync();

    /// <summary>Reparaciones en estado Lista, pendientes de entrega.</summary>
    Task<IReadOnlyList<Reparacion>> ObtenerListasParaEntregarAsync();

    /// <summary>
    /// Suma de los totales de las reparaciones entregadas en el mes indicado (RD$).
    /// </summary>
    Task<decimal> ObtenerIngresosDelMesAsync(int anio, int mes);
}
