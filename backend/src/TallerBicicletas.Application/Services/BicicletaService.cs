using TallerBicicletas.Application.Common;
using TallerBicicletas.Application.DTOs;
using TallerBicicletas.Application.Interfaces;
using TallerBicicletas.Application.Mappings;
using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Exceptions;
using TallerBicicletas.Domain.Interfaces;

namespace TallerBicicletas.Application.Services;

/// <summary>Casos de uso de bicicletas.</summary>
public class BicicletaService : IBicicletaService
{
    private readonly IBicicletaRepositorio _bicicletas;
    private readonly IClienteRepositorio _clientes;

    public BicicletaService(IBicicletaRepositorio bicicletas, IClienteRepositorio clientes)
    {
        _bicicletas = bicicletas;
        _clientes = clientes;
    }

    public async Task<ServiceResult<IReadOnlyList<BicicletaDto>>> ObtenerTodasAsync()
    {
        var bicicletas = await _bicicletas.ObtenerTodosAsync();
        return ServiceResult<IReadOnlyList<BicicletaDto>>.Ok(bicicletas.Select(b => b.ADto()).ToList());
    }

    public async Task<ServiceResult<BicicletaDto>> ObtenerPorIdAsync(int id)
    {
        var bicicleta = await _bicicletas.ObtenerPorIdAsync(id);
        return bicicleta is null
            ? ServiceResult<BicicletaDto>.NoEncontrado($"No existe una bicicleta con Id {id}.")
            : ServiceResult<BicicletaDto>.Ok(bicicleta.ADto());
    }

    public async Task<ServiceResult<IReadOnlyList<BicicletaDto>>> ObtenerPorClienteAsync(int clienteId)
    {
        var bicicletas = await _bicicletas.ObtenerPorClienteAsync(clienteId);
        return ServiceResult<IReadOnlyList<BicicletaDto>>.Ok(bicicletas.Select(b => b.ADto()).ToList());
    }

    public async Task<ServiceResult<BicicletaDto>> BuscarPorNumeroSerieAsync(string numeroSerie)
    {
        var bicicleta = await _bicicletas.BuscarAsync(numeroSerie);
        return bicicleta is null
            ? ServiceResult<BicicletaDto>.NoEncontrado($"No se encontró una bicicleta con el número de serie '{numeroSerie}'.")
            : ServiceResult<BicicletaDto>.Ok(bicicleta.ADto());
    }

    public async Task<ServiceResult<IReadOnlyList<BicicletaDto>>> BuscarPorClienteYMarcaAsync(int clienteId, string marca)
    {
        var bicicletas = await _bicicletas.BuscarAsync(clienteId, marca);
        return ServiceResult<IReadOnlyList<BicicletaDto>>.Ok(bicicletas.Select(b => b.ADto()).ToList());
    }

    public async Task<ServiceResult<BicicletaDto>> CrearAsync(CrearBicicletaRequest request)
    {
        // RN-03: la bicicleta debe pertenecer a un cliente existente.
        if (!await _clientes.ExisteAsync(request.ClienteId))
            return ServiceResult<BicicletaDto>.Falla($"No existe un cliente con Id {request.ClienteId}.");

        // RN-04: el número de serie es único.
        if (await _bicicletas.ExisteNumeroSerieAsync(request.NumeroSerie))
            return ServiceResult<BicicletaDto>.Conflicto(
                $"Ya existe una bicicleta con el número de serie '{request.NumeroSerie}' (RN-04).");

        try
        {
            var bicicleta = new Bicicleta(request.Marca, request.Modelo, request.NumeroSerie,
                request.ClienteId, request.Color, request.Descripcion);

            await _bicicletas.AgregarAsync(bicicleta);

            return ServiceResult<BicicletaDto>.Ok(bicicleta.ADto(), "Bicicleta registrada correctamente.");
        }
        catch (DomainException ex)
        {
            return ServiceResult<BicicletaDto>.Falla(ex.Message);
        }
    }

    public async Task<ServiceResult<BicicletaDto>> ActualizarAsync(int id, ActualizarBicicletaRequest request)
    {
        var bicicleta = await _bicicletas.ObtenerPorIdAsync(id);
        if (bicicleta is null)
            return ServiceResult<BicicletaDto>.NoEncontrado($"No existe una bicicleta con Id {id}.");

        if (!await _clientes.ExisteAsync(request.ClienteId))
            return ServiceResult<BicicletaDto>.Falla($"No existe un cliente con Id {request.ClienteId}.");

        // RN-04: el número de serie debe seguir siendo único (excluyendo esta bicicleta).
        if (await _bicicletas.ExisteNumeroSerieAsync(request.NumeroSerie, id))
            return ServiceResult<BicicletaDto>.Conflicto(
                $"Ya existe otra bicicleta con el número de serie '{request.NumeroSerie}' (RN-04).");

        try
        {
            bicicleta.ActualizarDatos(request.Marca, request.Modelo, request.NumeroSerie,
                request.Color, request.Descripcion, request.ClienteId);

            await _bicicletas.ActualizarAsync(bicicleta);

            return ServiceResult<BicicletaDto>.Ok(bicicleta.ADto(), "Bicicleta actualizada correctamente.");
        }
        catch (DomainException ex)
        {
            return ServiceResult<BicicletaDto>.Falla(ex.Message);
        }
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var bicicleta = await _bicicletas.ObtenerPorIdAsync(id);
        if (bicicleta is null)
            return ServiceResult.NoEncontrado($"No existe una bicicleta con Id {id}.");

        // RN-11: no se elimina una bicicleta con reparaciones activas.
        if (await _bicicletas.TieneReparacionActivaAsync(id))
            return ServiceResult.Conflicto(
                "No se puede eliminar la bicicleta porque tiene reparaciones activas (RN-11).");

        await _bicicletas.EliminarAsync(bicicleta);
        return ServiceResult.Ok("Bicicleta eliminada correctamente.");
    }
}
