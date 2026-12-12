using Microsoft.EntityFrameworkCore;
using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Enums;
using TallerBicicletas.Domain.Interfaces;
using TallerBicicletas.Infrastructure.Persistence;

namespace TallerBicicletas.Infrastructure.Repositories;

/// <summary>Repositorio de clientes con sus bicicletas precargadas.</summary>
public class ClienteRepositorio : RepositorioBase<Cliente>, IClienteRepositorio
{
    public ClienteRepositorio(TallerBicicletasDbContext context) : base(context)
    {
    }

    public override async Task<IReadOnlyList<Cliente>> ObtenerTodosAsync()
        => await Context.Clientes
            .AsNoTracking()
            .Include(c => c.Bicicletas)
            .OrderBy(c => c.Apellido)
            .ThenBy(c => c.Nombre)
            .ToListAsync();

    public override async Task<Cliente?> ObtenerPorIdAsync(int id)
        => await Context.Clientes
            .Include(c => c.Bicicletas)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> TieneReparacionesActivasAsync(int clienteId)
        => await Context.Reparaciones.AnyAsync(r =>
            r.Bicicleta!.ClienteId == clienteId
            && r.Estado != EstadoReparacion.Entregada
            && r.Estado != EstadoReparacion.Cancelada);
}
