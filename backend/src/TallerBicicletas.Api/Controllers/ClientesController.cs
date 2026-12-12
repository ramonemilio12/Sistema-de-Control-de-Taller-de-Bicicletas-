using Microsoft.AspNetCore.Mvc;
using TallerBicicletas.Application.DTOs;
using TallerBicicletas.Application.Interfaces;

namespace TallerBicicletas.Api.Controllers;

/// <summary>Gestión de clientes (RF-01 a RF-04).</summary>
public class ClientesController : ApiControllerBase
{
    private readonly IClienteService _servicio;

    public ClientesController(IClienteService servicio)
    {
        _servicio = servicio;
    }

    /// <summary>Lista todos los clientes.</summary>
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var resultado = await _servicio.ObtenerTodosAsync();
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Consulta un cliente por su identificador.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var resultado = await _servicio.ObtenerPorIdAsync(id);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Registra un cliente nuevo.</summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearClienteRequest request)
    {
        var resultado = await _servicio.CrearAsync(request);
        return resultado.Exito
            ? CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Valor!.Id }, resultado.Valor)
            : Problem(resultado);
    }

    /// <summary>Edita los datos de un cliente existente.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarClienteRequest request)
    {
        var resultado = await _servicio.ActualizarAsync(id, request);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Elimina un cliente (no permitido si tiene reparaciones activas).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var resultado = await _servicio.EliminarAsync(id);
        return resultado.Exito ? NoContent() : Problem(resultado);
    }
}
