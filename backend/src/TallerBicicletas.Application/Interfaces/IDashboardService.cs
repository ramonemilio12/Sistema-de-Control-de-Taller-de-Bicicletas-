using TallerBicicletas.Application.Common;
using TallerBicicletas.Application.DTOs;

namespace TallerBicicletas.Application.Interfaces;

/// <summary>Contrato de los indicadores del tablero (RF-21 a RF-23).</summary>
public interface IDashboardService
{
    /// <summary>Devuelve reparaciones activas, listas para entregar e ingresos del mes.</summary>
    Task<ServiceResult<DashboardDto>> ObtenerResumenAsync();
}
