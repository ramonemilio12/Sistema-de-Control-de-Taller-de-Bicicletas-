using TallerBicicletas.Domain.Entities;

namespace TallerBicicletas.Domain.Interfaces;

/// <summary>Repositorio de clientes.</summary>
public interface IClienteRepositorio : IRepositorio<Cliente>
{
    /// <summary>Indica si el cliente tiene al menos una reparación activa.</summary>
    Task<bool> TieneReparacionesActivasAsync(int clienteId);
}
