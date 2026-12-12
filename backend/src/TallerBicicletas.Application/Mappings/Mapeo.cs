using TallerBicicletas.Application.DTOs;
using TallerBicicletas.Domain.Entities;

namespace TallerBicicletas.Application.Mappings;

/// <summary>
/// Métodos de extensión que convierten entidades de dominio en DTOs.
/// Se centralizan aquí para no repetir la conversión en los servicios.
/// </summary>
public static class Mapeo
{
    public static ClienteDto ADto(this Cliente cliente) => new(
        cliente.Id,
        cliente.Nombre,
        cliente.Apellido,
        cliente.NombreCompleto,
        cliente.Telefono,
        cliente.Email,
        cliente.Direccion,
        cliente.FechaRegistro,
        cliente.Bicicletas.Count);

    public static TecnicoDto ADto(this Tecnico tecnico) => new(
        tecnico.Id,
        tecnico.Nombre,
        tecnico.Apellido,
        tecnico.NombreCompleto,
        tecnico.Especialidad,
        tecnico.Activo,
        tecnico.Telefono,
        tecnico.Email,
        tecnico.Direccion,
        tecnico.FechaRegistro);

    public static BicicletaDto ADto(this Bicicleta bicicleta) => new(
        bicicleta.Id,
        bicicleta.Marca,
        bicicleta.Modelo,
        bicicleta.Color,
        bicicleta.NumeroSerie,
        bicicleta.Descripcion,
        bicicleta.FechaIngreso,
        bicicleta.ClienteId,
        bicicleta.Cliente?.NombreCompleto ?? string.Empty,
        bicicleta.ObtenerResumen());

    public static DiagnosticoDto ADto(this Diagnostico diagnostico) => new(
        diagnostico.Id,
        diagnostico.Descripcion,
        diagnostico.Recomendaciones,
        diagnostico.CostoEstimado,
        diagnostico.FechaDiagnostico);

    public static ReparacionDto ADto(this Reparacion reparacion) => new(
        reparacion.Id,
        reparacion.NumeroOrden,
        reparacion.Tipo,
        reparacion.Estado,
        reparacion.FechaRecepcion,
        reparacion.FechaEntrega,
        reparacion.ManoDeObra,
        reparacion.CostoPiezas,
        // El total se calcula con el método abstracto (POLIMORFISMO).
        reparacion.CalcularCostoTotal(),
        reparacion.BicicletaId,
        reparacion.Bicicleta?.ObtenerResumen() ?? string.Empty,
        reparacion.Bicicleta?.ClienteId ?? 0,
        reparacion.Bicicleta?.Cliente?.NombreCompleto ?? string.Empty,
        reparacion.TecnicoId,
        reparacion.Tecnico?.NombreCompleto ?? string.Empty,
        reparacion.Diagnostico is not null);

    public static ReparacionDetalleDto ADetalleDto(this Reparacion reparacion) => new(
        reparacion.Id,
        reparacion.NumeroOrden,
        reparacion.Tipo,
        reparacion.Estado,
        reparacion.FechaRecepcion,
        reparacion.FechaEntrega,
        reparacion.ManoDeObra,
        reparacion.CostoPiezas,
        reparacion.CalcularCostoTotal(),
        reparacion.BicicletaId,
        reparacion.Bicicleta?.ObtenerResumen() ?? string.Empty,
        reparacion.Bicicleta?.NumeroSerie ?? string.Empty,
        reparacion.Bicicleta?.ClienteId ?? 0,
        reparacion.Bicicleta?.Cliente?.NombreCompleto ?? string.Empty,
        reparacion.TecnicoId,
        reparacion.Tecnico?.NombreCompleto ?? string.Empty,
        reparacion.Tecnico?.Especialidad ?? string.Empty,
        // Campos propios de cada subtipo de reparación.
        (reparacion as ReparacionPreventiva)?.RevisionCompleta,
        (reparacion as ReparacionPreventiva)?.ProximoMantenimiento,
        (reparacion as ReparacionCorrectiva)?.EsGarantia,
        (reparacion as ReparacionCorrectiva)?.Severidad,
        reparacion.Diagnostico?.ADto());
}
