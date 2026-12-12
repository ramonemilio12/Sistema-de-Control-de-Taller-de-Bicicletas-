using Microsoft.AspNetCore.Mvc;
using TallerBicicletas.Application.Common;

namespace TallerBicicletas.Api.Controllers;

/// <summary>
/// Controlador base de la API. Aporta la traducción de un
/// <see cref="ServiceResult"/> fallido al código HTTP correcto (RNF-01).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>Convierte un resultado fallido en 400, 404 o 409 según su tipo.</summary>
    protected IActionResult Problem(ServiceResult resultado)
    {
        var cuerpo = new
        {
            exito = false,
            mensaje = resultado.Mensaje,
            errores = resultado.Errores
        };

        return resultado.Tipo switch
        {
            TipoResultado.NoEncontrado => NotFound(cuerpo),
            TipoResultado.Conflicto => Conflict(cuerpo),
            _ => BadRequest(cuerpo)
        };
    }
}
