using Microsoft.EntityFrameworkCore;
using TallerBicicletas.Domain.Exceptions;

namespace TallerBicicletas.Api.Middleware;

/// <summary>
/// Middleware de manejo centralizado de errores (RNF-04). Convierte las
/// excepciones no controladas en respuestas JSON uniformes con el código
/// HTTP adecuado.
/// </summary>
public class ManejadorErroresMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ManejadorErroresMiddleware> _logger;

    public ManejadorErroresMiddleware(RequestDelegate next, ILogger<ManejadorErroresMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            // Violación de una regla de negocio del dominio.
            await EscribirRespuestaAsync(context, StatusCodes.Status400BadRequest,
                "Regla de negocio no cumplida.", ex.Message);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al guardar cambios en la base de datos.");
            await EscribirRespuestaAsync(context, StatusCodes.Status409Conflict,
                "No se pudo completar la operación porque existen datos relacionados que lo impiden.",
                "Puede haber reparaciones, bicicletas u otros registros asociados.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado en la API.");
            await EscribirRespuestaAsync(context, StatusCodes.Status500InternalServerError,
                "Ocurrió un error inesperado en el servidor.",
                "Contacte al administrador del sistema.");
        }
    }

    private static async Task EscribirRespuestaAsync(HttpContext context, int codigo, string mensaje, string detalle)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.Clear();
        context.Response.StatusCode = codigo;
        context.Response.ContentType = "application/json; charset=utf-8";

        var respuesta = new
        {
            exito = false,
            mensaje,
            errores = new[] { detalle }
        };

        await context.Response.WriteAsJsonAsync(respuesta);
    }
}
