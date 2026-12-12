using Microsoft.AspNetCore.Mvc;
using TallerBicicletas.Application.DTOs;
using TallerBicicletas.Application.Interfaces;

namespace TallerBicicletas.Api.Controllers;

/// <summary>Gestión de órdenes de reparación (RF-13 a RF-20).</summary>
public class ReparacionesController : ApiControllerBase
{
    private readonly IReparacionService _servicio;

    public ReparacionesController(IReparacionService servicio)
    {
        _servicio = servicio;
    }

    /// <summary>Lista y filtra reparaciones por cliente, estado, técnico y fechas (RF-20).</summary>
    [HttpGet]
    public async Task<IActionResult> Filtrar([FromQuery] FiltroReparacionRequest filtro)
    {
        var resultado = await _servicio.FiltrarAsync(filtro);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Consulta el detalle de una reparación.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var resultado = await _servicio.ObtenerPorIdAsync(id);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Historial de reparaciones de una bicicleta (RF-19).</summary>
    [HttpGet("bicicleta/{bicicletaId:int}")]
    public async Task<IActionResult> ObtenerPorBicicleta(int bicicletaId)
    {
        var resultado = await _servicio.ObtenerPorBicicletaAsync(bicicletaId);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Calcula el total de la orden aplicando un descuento (RF-18).</summary>
    [HttpGet("{id:int}/costo")]
    public async Task<IActionResult> CalcularCosto(int id, [FromQuery] decimal descuento = 0m)
    {
        var resultado = await _servicio.CalcularCostoConDescuentoAsync(id, descuento);
        return resultado.Exito
            ? Ok(new { reparacionId = id, descuento, costoTotal = resultado.Valor })
            : Problem(resultado);
    }

    /// <summary>Crea una orden de reparación preventiva o correctiva (RF-13).</summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearReparacionRequest request)
    {
        var resultado = await _servicio.CrearAsync(request);
        return resultado.Exito
            ? CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Valor!.Id }, resultado.Valor)
            : Problem(resultado);
    }

    /// <summary>Registra o actualiza el diagnóstico de la orden (RF-15).</summary>
    [HttpPost("{id:int}/diagnostico")]
    public async Task<IActionResult> RegistrarDiagnostico(int id, [FromBody] RegistrarDiagnosticoRequest request)
    {
        var resultado = await _servicio.RegistrarDiagnosticoAsync(id, request);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Cambia el estado de la orden validando las transiciones (RF-16).</summary>
    [HttpPut("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoRequest request)
    {
        var resultado = await _servicio.CambiarEstadoAsync(id, request);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Registra mano de obra y costo de piezas (RF-17).</summary>
    [HttpPut("{id:int}/costos")]
    public async Task<IActionResult> ActualizarCostos(int id, [FromBody] ActualizarCostosRequest request)
    {
        var resultado = await _servicio.ActualizarCostosAsync(id, request);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Asigna un técnico activo a la orden (RF-14).</summary>
    [HttpPut("{id:int}/tecnico")]
    public async Task<IActionResult> AsignarTecnico(int id, [FromBody] AsignarTecnicoRequest request)
    {
        var resultado = await _servicio.AsignarTecnicoAsync(id, request);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }
}
