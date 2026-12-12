using TallerBicicletas.Application.Common;
using TallerBicicletas.Application.DTOs;
using TallerBicicletas.Application.Interfaces;
using TallerBicicletas.Application.Mappings;
using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Enums;
using TallerBicicletas.Domain.Exceptions;
using TallerBicicletas.Domain.Interfaces;

namespace TallerBicicletas.Application.Services;

/// <summary>
/// Casos de uso de órdenes de reparación. Aquí se ve el POLIMORFISMO: la orden
/// se crea como <see cref="ReparacionPreventiva"/> o <see cref="ReparacionCorrectiva"/>
/// y el costo total se calcula con el método sobrescrito de cada subclase.
/// </summary>
public class ReparacionService : IReparacionService
{
    private readonly IReparacionRepositorio _reparaciones;
    private readonly IBicicletaRepositorio _bicicletas;
    private readonly ITecnicoRepositorio _tecnicos;

    public ReparacionService(
        IReparacionRepositorio reparaciones,
        IBicicletaRepositorio bicicletas,
        ITecnicoRepositorio tecnicos)
    {
        _reparaciones = reparaciones;
        _bicicletas = bicicletas;
        _tecnicos = tecnicos;
    }

    public async Task<ServiceResult<IReadOnlyList<ReparacionDto>>> ObtenerTodasAsync()
    {
        var reparaciones = await _reparaciones.ObtenerTodosAsync();
        return ServiceResult<IReadOnlyList<ReparacionDto>>.Ok(reparaciones.Select(r => r.ADto()).ToList());
    }

    public async Task<ServiceResult<ReparacionDetalleDto>> ObtenerPorIdAsync(int id)
    {
        var reparacion = await _reparaciones.ObtenerPorIdAsync(id);
        return reparacion is null
            ? ServiceResult<ReparacionDetalleDto>.NoEncontrado($"No existe una reparación con Id {id}.")
            : ServiceResult<ReparacionDetalleDto>.Ok(reparacion.ADetalleDto());
    }

    public async Task<ServiceResult<IReadOnlyList<ReparacionDto>>> ObtenerPorBicicletaAsync(int bicicletaId)
    {
        var reparaciones = await _reparaciones.ObtenerPorBicicletaAsync(bicicletaId);
        return ServiceResult<IReadOnlyList<ReparacionDto>>.Ok(reparaciones.Select(r => r.ADto()).ToList());
    }

    public async Task<ServiceResult<IReadOnlyList<ReparacionDto>>> FiltrarAsync(FiltroReparacionRequest filtro)
    {
        var reparaciones = await _reparaciones.FiltrarAsync(
            filtro.ClienteId, filtro.Estado, filtro.TecnicoId, filtro.Desde, filtro.Hasta);

        return ServiceResult<IReadOnlyList<ReparacionDto>>.Ok(reparaciones.Select(r => r.ADto()).ToList());
    }

    public async Task<ServiceResult<ReparacionDetalleDto>> CrearAsync(CrearReparacionRequest request)
    {
        // RN-05: la reparación debe estar asociada a una bicicleta existente.
        if (!await _bicicletas.ExisteAsync(request.BicicletaId))
            return ServiceResult<ReparacionDetalleDto>.Falla($"No existe una bicicleta con Id {request.BicicletaId}.");

        // RN-13: solo técnicos activos pueden recibir órdenes nuevas.
        var tecnico = await _tecnicos.ObtenerPorIdAsync(request.TecnicoId);
        if (tecnico is null)
            return ServiceResult<ReparacionDetalleDto>.Falla($"No existe un técnico con Id {request.TecnicoId}.");
        if (!tecnico.Activo)
            return ServiceResult<ReparacionDetalleDto>.Conflicto(
                "El técnico seleccionado está inactivo y no puede recibir reparaciones (RN-13).");

        try
        {
            // RF-13: número de orden único generado por el sistema (REP-AAAA-0000).
            var secuencia = await _reparaciones.ObtenerSiguienteSecuenciaOrdenAsync(DateTime.Now.Year);
            var numeroOrden = $"REP-{DateTime.Now.Year}-{secuencia:D4}";

            // RN-16 / POLIMORFISMO: se instancia la subclase concreta según el tipo.
            Reparacion reparacion = request.Tipo == TipoReparacion.Preventiva
                ? new ReparacionPreventiva(numeroOrden, request.BicicletaId, request.TecnicoId,
                    request.ManoDeObra, request.CostoPiezas, request.RevisionCompleta, request.ProximoMantenimiento)
                : new ReparacionCorrectiva(numeroOrden, request.BicicletaId, request.TecnicoId,
                    request.ManoDeObra, request.CostoPiezas, request.EsGarantia, request.Severidad);

            await _reparaciones.AgregarAsync(reparacion);

            // Se vuelve a leer para incluir las relaciones y poder armar el detalle.
            var creada = await _reparaciones.ObtenerPorIdAsync(reparacion.Id);
            return ServiceResult<ReparacionDetalleDto>.Ok(
                (creada ?? reparacion).ADetalleDto(), "Orden de reparación creada correctamente.");
        }
        catch (DomainException ex)
        {
            return ServiceResult<ReparacionDetalleDto>.Falla(ex.Message);
        }
    }

    public async Task<ServiceResult<ReparacionDetalleDto>> RegistrarDiagnosticoAsync(int id, RegistrarDiagnosticoRequest request)
    {
        var reparacion = await _reparaciones.ObtenerPorIdAsync(id);
        if (reparacion is null)
            return ServiceResult<ReparacionDetalleDto>.NoEncontrado($"No existe una reparación con Id {id}.");

        try
        {
            reparacion.RegistrarDiagnostico(request.Descripcion, request.Recomendaciones, request.CostoEstimado);
            await _reparaciones.ActualizarAsync(reparacion);

            return ServiceResult<ReparacionDetalleDto>.Ok(
                reparacion.ADetalleDto(), "Diagnóstico registrado correctamente.");
        }
        catch (DomainException ex)
        {
            return ServiceResult<ReparacionDetalleDto>.Falla(ex.Message);
        }
    }

    public async Task<ServiceResult<ReparacionDto>> CambiarEstadoAsync(int id, CambiarEstadoRequest request)
    {
        var reparacion = await _reparaciones.ObtenerPorIdAsync(id);
        if (reparacion is null)
            return ServiceResult<ReparacionDto>.NoEncontrado($"No existe una reparación con Id {id}.");

        try
        {
            // El dominio valida la transición (RN-06) y fija la fecha de entrega (RN-09).
            reparacion.CambiarEstado(request.NuevoEstado);
            await _reparaciones.ActualizarAsync(reparacion);

            return ServiceResult<ReparacionDto>.Ok(reparacion.ADto(),
                $"Estado actualizado a '{reparacion.Estado}' correctamente.");
        }
        catch (DomainException ex)
        {
            return ServiceResult<ReparacionDto>.Falla(ex.Message);
        }
    }

    public async Task<ServiceResult<ReparacionDto>> ActualizarCostosAsync(int id, ActualizarCostosRequest request)
    {
        var reparacion = await _reparaciones.ObtenerPorIdAsync(id);
        if (reparacion is null)
            return ServiceResult<ReparacionDto>.NoEncontrado($"No existe una reparación con Id {id}.");

        try
        {
            // El dominio impide modificar costos en órdenes cerradas (RN-08).
            reparacion.RegistrarCostos(request.ManoDeObra, request.CostoPiezas);
            await _reparaciones.ActualizarAsync(reparacion);

            return ServiceResult<ReparacionDto>.Ok(reparacion.ADto(), "Costos actualizados correctamente.");
        }
        catch (DomainException ex)
        {
            return ServiceResult<ReparacionDto>.Falla(ex.Message);
        }
    }

    public async Task<ServiceResult<ReparacionDto>> AsignarTecnicoAsync(int id, AsignarTecnicoRequest request)
    {
        var reparacion = await _reparaciones.ObtenerPorIdAsync(id);
        if (reparacion is null)
            return ServiceResult<ReparacionDto>.NoEncontrado($"No existe una reparación con Id {id}.");

        // RN-13: solo técnicos activos.
        var tecnico = await _tecnicos.ObtenerPorIdAsync(request.TecnicoId);
        if (tecnico is null)
            return ServiceResult<ReparacionDto>.Falla($"No existe un técnico con Id {request.TecnicoId}.");
        if (!tecnico.Activo)
            return ServiceResult<ReparacionDto>.Conflicto(
                "El técnico seleccionado está inactivo y no puede asignarse (RN-13).");

        try
        {
            reparacion.AsignarTecnico(request.TecnicoId);
            await _reparaciones.ActualizarAsync(reparacion);

            var actualizada = await _reparaciones.ObtenerPorIdAsync(id);
            return ServiceResult<ReparacionDto>.Ok((actualizada ?? reparacion).ADto(),
                "Técnico asignado correctamente.");
        }
        catch (DomainException ex)
        {
            return ServiceResult<ReparacionDto>.Falla(ex.Message);
        }
    }

    public async Task<ServiceResult<decimal>> CalcularCostoConDescuentoAsync(int id, decimal descuento)
    {
        var reparacion = await _reparaciones.ObtenerPorIdAsync(id);
        if (reparacion is null)
            return ServiceResult<decimal>.NoEncontrado($"No existe una reparación con Id {id}.");

        try
        {
            // RF-18: se invoca la SOBRECARGA CalcularCostoTotal(decimal descuento).
            var total = reparacion.CalcularCostoTotal(descuento);
            return ServiceResult<decimal>.Ok(total);
        }
        catch (DomainException ex)
        {
            return ServiceResult<decimal>.Falla(ex.Message);
        }
    }
}
