using Microsoft.AspNetCore.Mvc;
using TallerBicicletas.Application.DTOs;
using TallerBicicletas.Application.Interfaces;

namespace TallerBicicletas.Api.Controllers;

/// <summary>Gestión de bicicletas (RF-05 a RF-10).</summary>
public class BicicletasController : ApiControllerBase
{
    private readonly IBicicletaService _servicio;

    public BicicletasController(IBicicletaService servicio)
    {
        _servicio = servicio;
    }

    /// <summary>Lista todas las bicicletas.</summary>
    [HttpGet]
    public async Task<IActionResult> ObtenerTodas()
    {
        var resultado = await _servicio.ObtenerTodasAsync();
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Consulta una bicicleta por su identificador.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var resultado = await _servicio.ObtenerPorIdAsync(id);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Lista las bicicletas de un cliente (RF-07).</summary>
    [HttpGet("cliente/{clienteId:int}")]
    public async Task<IActionResult> ObtenerPorCliente(int clienteId)
    {
        var resultado = await _servicio.ObtenerPorClienteAsync(clienteId);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>
    /// Busca bicicletas por número de serie (RF-08) o por cliente + marca (RF-09).
    /// Usa las sobrecargas de búsqueda definidas en el dominio.
    /// </summary>
    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar(
        [FromQuery] string? numeroSerie,
        [FromQuery] int? clienteId,
        [FromQuery] string? marca)
    {
        if (!string.IsNullOrWhiteSpace(numeroSerie))
        {
            var porSerie = await _servicio.BuscarPorNumeroSerieAsync(numeroSerie);
            return porSerie.Exito ? Ok(porSerie.Valor) : Problem(porSerie);
        }

        if (clienteId.HasValue && !string.IsNullOrWhiteSpace(marca))
        {
            var porCliente = await _servicio.BuscarPorClienteYMarcaAsync(clienteId.Value, marca);
            return porCliente.Exito ? Ok(porCliente.Valor) : Problem(porCliente);
        }

        return BadRequest(new
        {
            exito = false,
            mensaje = "Indique 'numeroSerie' o bien 'clienteId' y 'marca' para realizar la búsqueda.",
            errores = Array.Empty<string>()
        });
    }

    /// <summary>Registra una bicicleta nueva asociada a un cliente.</summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearBicicletaRequest request)
    {
        var resultado = await _servicio.CrearAsync(request);
        return resultado.Exito
            ? CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Valor!.Id }, resultado.Valor)
            : Problem(resultado);
    }

    /// <summary>Edita los datos de una bicicleta existente.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarBicicletaRequest request)
    {
        var resultado = await _servicio.ActualizarAsync(id, request);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Elimina una bicicleta (no permitido si tiene reparaciones activas).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var resultado = await _servicio.EliminarAsync(id);
        return resultado.Exito ? NoContent() : Problem(resultado);
    }
}
