using TallerBicicletas.Domain.Entities;

namespace TallerBicicletas.Domain.Interfaces;

/// <summary>
/// Repositorio de bicicletas. Expone la BÚSQUEDA SOBRECARGADA exigida por el
/// proyecto: por número de serie o por cliente + marca (mismo nombre de método,
/// distinta firma).
/// </summary>
public interface IBicicletaRepositorio : IRepositorio<Bicicleta>
{
    /// <summary>Busca una bicicleta por su número de serie (resultado único).</summary>
    Task<Bicicleta?> BuscarAsync(string numeroSerie);

    /// <summary>Busca bicicletas por cliente y marca (resultado múltiple).</summary>
    Task<IReadOnlyList<Bicicleta>> BuscarAsync(int clienteId, string marca);

    /// <summary>Obtiene todas las bicicletas de un cliente.</summary>
    Task<IReadOnlyList<Bicicleta>> ObtenerPorClienteAsync(int clienteId);

    /// <summary>Indica si existe una bicicleta con el número de serie dado.</summary>
    Task<bool> ExisteNumeroSerieAsync(string numeroSerie, int? excluirId = null);

    /// <summary>Indica si la bicicleta tiene al menos una reparación activa.</summary>
    Task<bool> TieneReparacionActivaAsync(int bicicletaId);
}
