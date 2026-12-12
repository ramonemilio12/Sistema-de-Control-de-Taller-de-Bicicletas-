using TallerBicicletas.Application.Common;
using TallerBicicletas.Application.DTOs;
using TallerBicicletas.Application.Interfaces;
using TallerBicicletas.Application.Mappings;
using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Exceptions;
using TallerBicicletas.Domain.Interfaces;

namespace TallerBicicletas.Application.Services;

/// <summary>Casos de uso de clientes. Usa el repositorio de clientes y traduce el dominio a DTOs.</summary>
public class ClienteService : IClienteService
{
    private readonly IClienteRepositorio _clientes;

    public ClienteService(IClienteRepositorio clientes)
    {
        _clientes = clientes;
    }

    public async Task<ServiceResult<IReadOnlyList<ClienteDto>>> ObtenerTodosAsync()
    {
        var clientes = await _clientes.ObtenerTodosAsync();
        return ServiceResult<IReadOnlyList<ClienteDto>>.Ok(clientes.Select(c => c.ADto()).ToList());
    }

    public async Task<ServiceResult<ClienteDto>> ObtenerPorIdAsync(int id)
    {
        var cliente = await _clientes.ObtenerPorIdAsync(id);
        return cliente is null
            ? ServiceResult<ClienteDto>.NoEncontrado($"No existe un cliente con Id {id}.")
            : ServiceResult<ClienteDto>.Ok(cliente.ADto());
    }

    public async Task<ServiceResult<ClienteDto>> CrearAsync(CrearClienteRequest request)
    {
        try
        {
            // El constructor del dominio valida los datos obligatorios (encapsulamiento).
            var cliente = new Cliente(request.Nombre, request.Apellido,
                request.Telefono, request.Email, request.Direccion);

            await _clientes.AgregarAsync(cliente);

            return ServiceResult<ClienteDto>.Ok(cliente.ADto(), "Cliente registrado correctamente.");
        }
        catch (DomainException ex)
        {
            return ServiceResult<ClienteDto>.Falla(ex.Message);
        }
    }

    public async Task<ServiceResult<ClienteDto>> ActualizarAsync(int id, ActualizarClienteRequest request)
    {
        var cliente = await _clientes.ObtenerPorIdAsync(id);
        if (cliente is null)
            return ServiceResult<ClienteDto>.NoEncontrado($"No existe un cliente con Id {id}.");

        try
        {
            cliente.ActualizarDatos(request.Nombre, request.Apellido,
                request.Telefono, request.Email, request.Direccion);

            await _clientes.ActualizarAsync(cliente);

            return ServiceResult<ClienteDto>.Ok(cliente.ADto(), "Cliente actualizado correctamente.");
        }
        catch (DomainException ex)
        {
            return ServiceResult<ClienteDto>.Falla(ex.Message);
        }
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var cliente = await _clientes.ObtenerPorIdAsync(id);
        if (cliente is null)
            return ServiceResult.NoEncontrado($"No existe un cliente con Id {id}.");

        // RN-12: no se elimina un cliente con reparaciones activas.
        if (await _clientes.TieneReparacionesActivasAsync(id))
            return ServiceResult.Conflicto(
                "No se puede eliminar el cliente porque tiene reparaciones activas (RN-12).");

        await _clientes.EliminarAsync(cliente);
        return ServiceResult.Ok("Cliente eliminado correctamente.");
    }
}
