using Microsoft.EntityFrameworkCore;
using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Interfaces;
using TallerBicicletas.Infrastructure.Persistence;

namespace TallerBicicletas.Infrastructure.Repositories;

/// <summary>Repositorio de técnicos.</summary>
public class TecnicoRepositorio : RepositorioBase<Tecnico>, ITecnicoRepositorio
{
    public TecnicoRepositorio(TallerBicicletasDbContext context) : base(context)
    {
    }

    public override async Task<IReadOnlyList<Tecnico>> ObtenerTodosAsync()
        => await Context.Tecnicos
            .AsNoTracking()
            .OrderBy(t => t.Apellido)
            .ThenBy(t => t.Nombre)
            .ToListAsync();
}
