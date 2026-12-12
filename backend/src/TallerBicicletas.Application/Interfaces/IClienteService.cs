using TallerBicicletas.Application.Common;
using TallerBicicletas.Application.DTOs;

namespace TallerBicicletas.Application.Interfaces;

/// <summary>Contrato de los casos de uso relacionados con clientes (RF-01 a RF-04).</summary>
public interface IClienteService
{
    /// <summary>Lista todos los clientes.</summary>
    Task<ServiceResult<IReadOnlyList<ClienteDto>>> ObtenerTodosAsync();

    /// <summary>Obtiene un cliente por su identificador.</summary>
    Task<ServiceResult<ClienteDto>> ObtenerPorIdAsync(int id);

    /// <summary>Registra un cliente nuevo.</summary>
    Task<ServiceResult<ClienteDto>> CrearAsync(CrearClienteRequest request);

    /// <summary>Actualiza los datos de un cliente existente.</summary>
    Task<ServiceResult<ClienteDto>> ActualizarAsync(int id, ActualizarClienteRequest request);

    /// <summary>Elimina un cliente (solo si no tiene reparaciones activas, RN-12).</summary>
    Task<ServiceResult> EliminarAsync(int id);
}
