using Microsoft.AspNetCore.Mvc;
using TallerBicicletas.Application.Interfaces;

namespace TallerBicicletas.Api.Controllers;

/// <summary>Indicadores del taller (RF-21 a RF-23).</summary>
public class DashboardController : ApiControllerBase
{
    private readonly IDashboardService _servicio;

    public DashboardController(IDashboardService servicio)
    {
        _servicio = servicio;
    }

    /// <summary>
    /// Devuelve reparaciones activas, listas para entregar e ingresos del mes.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ObtenerResumen()
    {
        var resultado = await _servicio.ObtenerResumenAsync();
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }
}
