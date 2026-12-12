using TallerBicicletas.Application.Common;
using TallerBicicletas.Application.DTOs;
using TallerBicicletas.Application.Interfaces;
using TallerBicicletas.Application.Mappings;
using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Exceptions;
using TallerBicicletas.Domain.Interfaces;

namespace TallerBicicletas.Application.Services;

/// <summary>Casos de uso de técnicos.</summary>
public class TecnicoService : ITecnicoService
{
    private readonly ITecnicoRepositorio _tecnicos;

    public TecnicoService(ITecnicoRepositorio tecnicos)
    {
        _tecnicos = tecnicos;
    }

    public async Task<ServiceResult<IReadOnlyList<TecnicoDto>>> ObtenerTodosAsync()
    {
        var tecnicos = await _tecnicos.ObtenerTodosAsync();
        return ServiceResult<IReadOnlyList<TecnicoDto>>.Ok(tecnicos.Select(t => t.ADto()).ToList());
    }

    public async Task<ServiceResult<TecnicoDto>> ObtenerPorIdAsync(int id)
    {
        var tecnico = await _tecnicos.ObtenerPorIdAsync(id);
        return tecnico is null
            ? ServiceResult<TecnicoDto>.NoEncontrado($"No existe un técnico con Id {id}.")
            : ServiceResult<TecnicoDto>.Ok(tecnico.ADto());
    }

    public async Task<ServiceResult<TecnicoDto>> CrearAsync(CrearTecnicoRequest request)
    {
        try
        {
            var tecnico = new Tecnico(request.Nombre, request.Apellido, request.Especialidad,
                request.Telefono, request.Email, request.Direccion);

            await _tecnicos.AgregarAsync(tecnico);

            return ServiceResult<TecnicoDto>.Ok(tecnico.ADto(), "Técnico registrado correctamente.");
        }
        catch (DomainException ex)
        {
            return ServiceResult<TecnicoDto>.Falla(ex.Message);
        }
    }

    public async Task<ServiceResult<TecnicoDto>> ActualizarAsync(int id, ActualizarTecnicoRequest request)
    {
        var tecnico = await _tecnicos.ObtenerPorIdAsync(id);
        if (tecnico is null)
            return ServiceResult<TecnicoDto>.NoEncontrado($"No existe un técnico con Id {id}.");

        try
        {
            tecnico.ActualizarDatos(request.Nombre, request.Apellido,
                request.Telefono, request.Email, request.Direccion);
            tecnico.CambiarEspecialidad(request.Especialidad);

            await _tecnicos.ActualizarAsync(tecnico);

            return ServiceResult<TecnicoDto>.Ok(tecnico.ADto(), "Técnico actualizado correctamente.");
        }
        catch (DomainException ex)
        {
            return ServiceResult<TecnicoDto>.Falla(ex.Message);
        }
    }

    public async Task<ServiceResult<TecnicoDto>> CambiarEstadoAsync(int id, bool activo)
    {
        var tecnico = await _tecnicos.ObtenerPorIdAsync(id);
        if (tecnico is null)
            return ServiceResult<TecnicoDto>.NoEncontrado($"No existe un técnico con Id {id}.");

        if (activo)
            tecnico.Activar();
        else
            tecnico.Desactivar();

        await _tecnicos.ActualizarAsync(tecnico);

        return ServiceResult<TecnicoDto>.Ok(tecnico.ADto(),
            activo ? "Técnico activado correctamente." : "Técnico desactivado correctamente.");
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var tecnico = await _tecnicos.ObtenerPorIdAsync(id);
        if (tecnico is null)
            return ServiceResult.NoEncontrado($"No existe un técnico con Id {id}.");

        await _tecnicos.EliminarAsync(tecnico);
        return ServiceResult.Ok("Técnico eliminado correctamente.");
    }
}
