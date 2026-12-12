using Microsoft.EntityFrameworkCore;
using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Enums;
using TallerBicicletas.Domain.Interfaces;
using TallerBicicletas.Infrastructure.Persistence;

namespace TallerBicicletas.Infrastructure.Repositories;

/// <summary>
/// Repositorio de bicicletas. Implementa la búsqueda sobrecargada
/// (por número de serie o por cliente + marca) definida en el dominio.
/// </summary>
public class BicicletaRepositorio : RepositorioBase<Bicicleta>, IBicicletaRepositorio
{
    public BicicletaRepositorio(TallerBicicletasDbContext context) : base(context)
    {
    }

    public override async Task<IReadOnlyList<Bicicleta>> ObtenerTodosAsync()
        => await Context.Bicicletas
            .AsNoTracking()
            .Include(b => b.Cliente)
            .OrderBy(b => b.Marca)
            .ThenBy(b => b.Modelo)
            .ToListAsync();

    public override async Task<Bicicleta?> ObtenerPorIdAsync(int id)
        => await Context.Bicicletas
            .Include(b => b.Cliente)
            .Include(b => b.Reparaciones)
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<Bicicleta?> BuscarAsync(string numeroSerie)
        => await Context.Bicicletas
            .AsNoTracking()
            .Include(b => b.Cliente)
            .FirstOrDefaultAsync(b => b.NumeroSerie == numeroSerie);

    public async Task<IReadOnlyList<Bicicleta>> BuscarAsync(int clienteId, string marca)
        => await Context.Bicicletas
            .AsNoTracking()
            .Include(b => b.Cliente)
            .Where(b => b.ClienteId == clienteId && b.Marca.Contains(marca))
            .OrderBy(b => b.Modelo)
            .ToListAsync();

    public async Task<IReadOnlyList<Bicicleta>> ObtenerPorClienteAsync(int clienteId)
        => await Context.Bicicletas
            .AsNoTracking()
            .Where(b => b.ClienteId == clienteId)
            .OrderBy(b => b.Marca)
            .ToListAsync();

    public async Task<bool> ExisteNumeroSerieAsync(string numeroSerie, int? excluirId = null)
        => await Context.Bicicletas.AnyAsync(b =>
            b.NumeroSerie == numeroSerie && (excluirId == null || b.Id != excluirId));

    public async Task<bool> TieneReparacionActivaAsync(int bicicletaId)
        => await Context.Reparaciones.AnyAsync(r =>
            r.BicicletaId == bicicletaId
            && r.Estado != EstadoReparacion.Entregada
            && r.Estado != EstadoReparacion.Cancelada);
}
