using Microsoft.EntityFrameworkCore;
using TallerBicicletas.Domain.Interfaces;
using TallerBicicletas.Infrastructure.Persistence;

namespace TallerBicicletas.Infrastructure.Repositories;

/// <summary>
/// Implementación genérica de repositorio sobre EF Core.
/// Los repositorios concretos heredan de aquí y solo agregan sus consultas
/// específicas, evitando repetir el CRUD básico.
/// </summary>
/// <typeparam name="T">Entidad de dominio.</typeparam>
public abstract class RepositorioBase<T> : IRepositorio<T> where T : class
{
    protected readonly TallerBicicletasDbContext Context;

    protected RepositorioBase(TallerBicicletasDbContext context)
    {
        Context = context;
    }

    public virtual async Task<T?> ObtenerPorIdAsync(int id)
        => await Context.Set<T>().FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);

    public virtual async Task<IReadOnlyList<T>> ObtenerTodosAsync()
        => await Context.Set<T>().AsNoTracking().ToListAsync();

    public virtual async Task<T> AgregarAsync(T entidad)
    {
        Context.Set<T>().Add(entidad);
        await Context.SaveChangesAsync();
        return entidad;
    }

    public virtual async Task ActualizarAsync(T entidad)
    {
        Context.Set<T>().Update(entidad);
        await Context.SaveChangesAsync();
    }

    public virtual async Task EliminarAsync(T entidad)
    {
        Context.Set<T>().Remove(entidad);
        await Context.SaveChangesAsync();
    }

    public virtual async Task<bool> ExisteAsync(int id)
        => await Context.Set<T>().AnyAsync(e => EF.Property<int>(e, "Id") == id);
}
