using TallerBicicletas.Application.Common;
using TallerBicicletas.Application.DTOs;

namespace TallerBicicletas.Application.Interfaces;

/// <summary>Contrato de los casos de uso de órdenes de reparación (RF-13 a RF-20).</summary>
public interface IReparacionService
{
    Task<ServiceResult<IReadOnlyList<ReparacionDto>>> ObtenerTodasAsync();

    Task<ServiceResult<ReparacionDetalleDto>> ObtenerPorIdAsync(int id);

    /// <summary>Historial de reparaciones de una bicicleta (RF-19).</summary>
    Task<ServiceResult<IReadOnlyList<ReparacionDto>>> ObtenerPorBicicletaAsync(int bicicletaId);

    /// <summary>Filtra por cliente, estado, técnico y rango de fechas (RF-20).</summary>
    Task<ServiceResult<IReadOnlyList<ReparacionDto>>> FiltrarAsync(FiltroReparacionRequest filtro);

    /// <summary>Crea una orden de reparación del tipo indicado (RF-13).</summary>
    Task<ServiceResult<ReparacionDetalleDto>> CrearAsync(CrearReparacionRequest request);

    /// <summary>Registra o actualiza el diagnóstico de la orden (RF-15).</summary>
    Task<ServiceResult<ReparacionDetalleDto>> RegistrarDiagnosticoAsync(int id, RegistrarDiagnosticoRequest request);

    /// <summary>Cambia el estado validando las transiciones permitidas (RF-16).</summary>
    Task<ServiceResult<ReparacionDto>> CambiarEstadoAsync(int id, CambiarEstadoRequest request);

    /// <summary>Registra mano de obra y costo de piezas (RF-17).</summary>
    Task<ServiceResult<ReparacionDto>> ActualizarCostosAsync(int id, ActualizarCostosRequest request);

    /// <summary>Asigna un técnico activo a la orden (RF-14).</summary>
    Task<ServiceResult<ReparacionDto>> AsignarTecnicoAsync(int id, AsignarTecnicoRequest request);

    /// <summary>Calcula el total aplicando un descuento (RF-18, sobrecarga de método).</summary>
    Task<ServiceResult<decimal>> CalcularCostoConDescuentoAsync(int id, decimal descuento);
}
