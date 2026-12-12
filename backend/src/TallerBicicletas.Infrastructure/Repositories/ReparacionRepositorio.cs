using Microsoft.EntityFrameworkCore;
using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Enums;
using TallerBicicletas.Domain.Interfaces;
using TallerBicicletas.Infrastructure.Persistence;

namespace TallerBicicletas.Infrastructure.Repositories;

/// <summary>Repositorio de órdenes de reparación con filtros e indicadores del dashboard.</summary>
public class ReparacionRepositorio : RepositorioBase<Reparacion>, IReparacionRepositorio
{
    public ReparacionRepositorio(TallerBicicletasDbContext context) : base(context)
    {
    }

    /// <summary>Consulta base con las relaciones que necesita la API.</summary>
    private IQueryable<Reparacion> Consulta()
        => Context.Reparaciones
            .AsNoTracking()
            .Include(r => r.Bicicleta)
                .ThenInclude(b => b!.Cliente)
            .Include(r => r.Tecnico)
            .Include(r => r.Diagnostico);

    /// <summary>
    /// Igual que <see cref="Consulta"/> pero con seguimiento de cambios, para
    /// poder modificar la orden (estado, costos, diagnóstico) y guardarla.
    /// </summary>
    private IQueryable<Reparacion> ConsultaConSeguimiento()
        => Context.Reparaciones
            .Include(r => r.Bicicleta)
                .ThenInclude(b => b!.Cliente)
            .Include(r => r.Tecnico)
            .Include(r => r.Diagnostico);

    public override async Task<IReadOnlyList<Reparacion>> ObtenerTodosAsync()
        => await Consulta().OrderByDescending(r => r.FechaRecepcion).ToListAsync();

    public override async Task<Reparacion?> ObtenerPorIdAsync(int id)
        => await ConsultaConSeguimiento().FirstOrDefaultAsync(r => r.Id == id);

    public async Task<int> ObtenerSiguienteSecuenciaOrdenAsync(int anio)
    {
        var prefijo = $"REP-{anio}-";

        var numeros = await Context.Reparaciones
            .Where(r => r.NumeroOrden.StartsWith(prefijo))
            .Select(r => r.NumeroOrden)
            .ToListAsync();

        var maximo = numeros
            .Select(n => int.TryParse(n[prefijo.Length..], out var valor) ? valor : 0)
            .DefaultIfEmpty(0)
            .Max();

        return maximo + 1;
    }

    public async Task<IReadOnlyList<Reparacion>> ObtenerPorBicicletaAsync(int bicicletaId)
        => await Consulta()
            .Where(r => r.BicicletaId == bicicletaId)
            .OrderByDescending(r => r.FechaRecepcion)
            .ToListAsync();

    public async Task<IReadOnlyList<Reparacion>> FiltrarAsync(
        int? clienteId, EstadoReparacion? estado, int? tecnicoId, DateTime? desde, DateTime? hasta)
    {
        var query = Consulta();

        if (clienteId.HasValue)
            query = query.Where(r => r.Bicicleta!.ClienteId == clienteId.Value);

        if (estado.HasValue)
            query = query.Where(r => r.Estado == estado.Value);

        if (tecnicoId.HasValue)
            query = query.Where(r => r.TecnicoId == tecnicoId.Value);

        if (desde.HasValue)
            query = query.Where(r => r.FechaRecepcion >= desde.Value.Date);

        if (hasta.HasValue)
        {
            var limite = hasta.Value.Date.AddDays(1);
            query = query.Where(r => r.FechaRecepcion < limite);
        }

        return await query.OrderByDescending(r => r.FechaRecepcion).ToListAsync();
    }

    public async Task<IReadOnlyList<Reparacion>> ObtenerActivasAsync()
        => await Consulta()
            .Where(r => r.Estado != EstadoReparacion.Entregada
                     && r.Estado != EstadoReparacion.Cancelada)
            .OrderBy(r => r.FechaRecepcion)
            .ToListAsync();

    public async Task<IReadOnlyList<Reparacion>> ObtenerListasParaEntregarAsync()
        => await Consulta()
            .Where(r => r.Estado == EstadoReparacion.Lista)
            .OrderBy(r => r.FechaRecepcion)
            .ToListAsync();

    public async Task<decimal> ObtenerIngresosDelMesAsync(int anio, int mes)
    {
        var inicio = new DateTime(anio, mes, 1);
        var fin = inicio.AddMonths(1);

        // Se traen las entregadas del mes y el costo se calcula con la lógica
        // de dominio (CalcularCostoTotal), que no se puede traducir a SQL.
        var entregadas = await Consulta()
            .Where(r => r.Estado == EstadoReparacion.Entregada
                     && r.FechaEntrega >= inicio
                     && r.FechaEntrega < fin)
            .ToListAsync();

        return entregadas.Sum(r => r.CalcularCostoTotal());
    }
}
