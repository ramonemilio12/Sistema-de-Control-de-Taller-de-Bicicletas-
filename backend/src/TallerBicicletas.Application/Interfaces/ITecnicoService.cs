using TallerBicicletas.Application.Common;
using TallerBicicletas.Application.DTOs;

namespace TallerBicicletas.Application.Interfaces;

/// <summary>Contrato de los casos de uso relacionados con técnicos (RF-11 y RF-12).</summary>
public interface ITecnicoService
{
    Task<ServiceResult<IReadOnlyList<TecnicoDto>>> ObtenerTodosAsync();

    Task<ServiceResult<TecnicoDto>> ObtenerPorIdAsync(int id);

    Task<ServiceResult<TecnicoDto>> CrearAsync(CrearTecnicoRequest request);

    Task<ServiceResult<TecnicoDto>> ActualizarAsync(int id, ActualizarTecnicoRequest request);

    /// <summary>Activa o desactiva un técnico (RN-13).</summary>
    Task<ServiceResult<TecnicoDto>> CambiarEstadoAsync(int id, bool activo);

    Task<ServiceResult> EliminarAsync(int id);
}
