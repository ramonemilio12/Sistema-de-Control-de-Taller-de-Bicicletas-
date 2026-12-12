using TallerBicicletas.Application.Common;
using TallerBicicletas.Application.DTOs;
using TallerBicicletas.Application.Interfaces;
using TallerBicicletas.Application.Mappings;
using TallerBicicletas.Domain.Interfaces;

namespace TallerBicicletas.Application.Services;

/// <summary>Indicadores del tablero (RF-21, RF-22 y RF-23).</summary>
public class DashboardService : IDashboardService
{
    private readonly IReparacionRepositorio _reparaciones;

    public DashboardService(IReparacionRepositorio reparaciones)
    {
        _reparaciones = reparaciones;
    }

    public async Task<ServiceResult<DashboardDto>> ObtenerResumenAsync()
    {
        var activas = await _reparaciones.ObtenerActivasAsync();
        var listas = await _reparaciones.ObtenerListasParaEntregarAsync();

        var hoy = DateTime.Now;
        var ingresos = await _reparaciones.ObtenerIngresosDelMesAsync(hoy.Year, hoy.Month);

        var dto = new DashboardDto(
            activas.Count,
            listas.Count,
            ingresos,
            hoy.Year,
            hoy.Month,
            activas.Select(r => r.ADto()).ToList(),
            listas.Select(r => r.ADto()).ToList());

        return ServiceResult<DashboardDto>.Ok(dto);
    }
}
