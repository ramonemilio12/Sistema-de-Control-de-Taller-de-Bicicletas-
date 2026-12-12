using TallerBicicletas.Application.Common;
using TallerBicicletas.Application.DTOs;

namespace TallerBicicletas.Application.Interfaces;

/// <summary>Contrato de los casos de uso relacionados con bicicletas (RF-05 a RF-10).</summary>
public interface IBicicletaService
{
    Task<ServiceResult<IReadOnlyList<BicicletaDto>>> ObtenerTodasAsync();

    Task<ServiceResult<BicicletaDto>> ObtenerPorIdAsync(int id);

    Task<ServiceResult<IReadOnlyList<BicicletaDto>>> ObtenerPorClienteAsync(int clienteId);

    /// <summary>Búsqueda por número de serie (RF-08). Usa la sobrecarga del repositorio.</summary>
    Task<ServiceResult<BicicletaDto>> BuscarPorNumeroSerieAsync(string numeroSerie);

    /// <summary>Búsqueda por cliente y marca (RF-09). Usa la sobrecarga del repositorio.</summary>
    Task<ServiceResult<IReadOnlyList<BicicletaDto>>> BuscarPorClienteYMarcaAsync(int clienteId, string marca);

    Task<ServiceResult<BicicletaDto>> CrearAsync(CrearBicicletaRequest request);

    Task<ServiceResult<BicicletaDto>> ActualizarAsync(int id, ActualizarBicicletaRequest request);

    /// <summary>Elimina una bicicleta (solo si no tiene reparaciones activas, RN-11).</summary>
    Task<ServiceResult> EliminarAsync(int id);
}
