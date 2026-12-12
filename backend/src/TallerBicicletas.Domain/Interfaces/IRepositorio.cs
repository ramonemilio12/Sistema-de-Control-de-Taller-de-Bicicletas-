namespace TallerBicicletas.Domain.Interfaces;

/// <summary>
/// Contrato genérico de repositorio. Desacopla la lógica de negocio del acceso
/// a datos: la capa de Infraestructura provee la implementación con EF Core.
/// </summary>
/// <typeparam name="T">Entidad de dominio.</typeparam>
public interface IRepositorio<T> where T : class
{
    /// <summary>Obtiene una entidad por su identificador, o null si no existe.</summary>
    Task<T?> ObtenerPorIdAsync(int id);

    /// <summary>Obtiene todas las entidades.</summary>
    Task<IReadOnlyList<T>> ObtenerTodosAsync();

    /// <summary>Agrega una nueva entidad y la devuelve con su Id asignado.</summary>
    Task<T> AgregarAsync(T entidad);

    /// <summary>Marca la entidad como modificada y persiste los cambios.</summary>
    Task ActualizarAsync(T entidad);

    /// <summary>Elimina la entidad indicada.</summary>
    Task EliminarAsync(T entidad);

    /// <summary>Indica si existe una entidad con el identificador dado.</summary>
    Task<bool> ExisteAsync(int id);
}
