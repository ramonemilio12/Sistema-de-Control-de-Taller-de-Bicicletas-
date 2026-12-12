namespace TallerBicicletas.Application.DTOs;

/// <summary>Indicadores del tablero (RF-21, RF-22 y RF-23).</summary>
public record DashboardDto(
    int ReparacionesActivas,
    int ListasParaEntregar,
    decimal IngresosDelMes,
    int Anio,
    int Mes,
    IReadOnlyList<ReparacionDto> ReparacionesActivasDetalle,
    IReadOnlyList<ReparacionDto> ListasParaEntregarDetalle);
