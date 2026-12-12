using Microsoft.AspNetCore.Mvc;
using TallerBicicletas.Application.DTOs;
using TallerBicicletas.Application.Interfaces;

namespace TallerBicicletas.Api.Controllers;

/// <summary>Gestión de técnicos (RF-11 y RF-12).</summary>
public class TecnicosController : ApiControllerBase
{
    private readonly ITecnicoService _servicio;

    public TecnicosController(ITecnicoService servicio)
    {
        _servicio = servicio;
    }

    /// <summary>Lista todos los técnicos.</summary>
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var resultado = await _servicio.ObtenerTodosAsync();
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Consulta un técnico por su identificador.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var resultado = await _servicio.ObtenerPorIdAsync(id);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Registra un técnico nuevo.</summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearTecnicoRequest request)
    {
        var resultado = await _servicio.CrearAsync(request);
        return resultado.Exito
            ? CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Valor!.Id }, resultado.Valor)
            : Problem(resultado);
    }

    /// <summary>Edita los datos de un técnico existente.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarTecnicoRequest request)
    {
        var resultado = await _servicio.ActualizarAsync(id, request);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Activa o desactiva un técnico.</summary>
    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoTecnicoRequest request)
    {
        var resultado = await _servicio.CambiarEstadoAsync(id, request.Activo);
        return resultado.Exito ? Ok(resultado.Valor) : Problem(resultado);
    }

    /// <summary>Elimina un técnico.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var resultado = await _servicio.EliminarAsync(id);
        return resultado.Exito ? NoContent() : Problem(resultado);
    }
}
