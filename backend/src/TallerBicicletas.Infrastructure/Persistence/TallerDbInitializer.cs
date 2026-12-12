using Microsoft.EntityFrameworkCore;
using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Enums;

namespace TallerBicicletas.Infrastructure.Persistence;

/// <summary>
/// Aplica las migraciones pendientes y carga datos de prueba (solo si la base
/// está vacía). Se invoca al iniciar la API.
/// </summary>
public static class TallerDbInitializer
{
    public static async Task SeedAsync(TallerBicicletasDbContext context)
    {
        // Crea/actualiza el esquema aplicando las migraciones.
        await context.Database.MigrateAsync();

        // Si ya hay clientes, se asume que los datos ya fueron cargados.
        if (await context.Clientes.AnyAsync())
            return;

        // ===== Clientes =====
        var juan = new Cliente("Juan", "Pérez", "809-555-1001", "juan.perez@example.com", "Calle Duarte #12, Santo Domingo");
        var maria = new Cliente("María", "Gómez", "809-555-1002", "maria.gomez@example.com", "Av. 27 de Febrero #45, Santiago");
        var carlos = new Cliente("Carlos", "Rodríguez", "809-555-1003", "carlos.rodriguez@example.com", "Calle San Juan #8, La Vega");

        context.Clientes.AddRange(juan, maria, carlos);

        // ===== Técnicos =====
        var pedro = new Tecnico("Pedro", "Martínez", "Frenos y transmisión", "809-555-2001", "pedro.martinez@taller.do");
        var luis = new Tecnico("Luis", "Fernández", "Suspensión y ruedas", "809-555-2002", "luis.fernandez@taller.do");
        var ana = new Tecnico("Ana", "Ramírez", "Bicicletas eléctricas", "809-555-2003", "ana.ramirez@taller.do");

        context.Tecnicos.AddRange(pedro, luis, ana);

        await context.SaveChangesAsync();

        // ===== Bicicletas =====
        var bici1 = new Bicicleta("Giant", "Talon 3 29", "GN2024-000123", juan.Id, "Negro / Azul",
            "Bicicleta de montaña, uso urbano y de fin de semana.");
        var bici2 = new Bicicleta("Trek", "Dual Sport 2", "TRK-DS2-88421", maria.Id, "Blanco",
            "Híbrida, usada a diario para transporte.");
        var bici3 = new Bicicleta("Specialized", "Allez Sport", "SP-ALZ-SP-33190", juan.Id, "Rojo",
            "Bicicleta de ruta. Ruido en el pedalier.");
        var bici4 = new Bicicleta("Scott", "Aspect 950", "SC-ASP950-22107", carlos.Id, "Verde",
            "MTB 29. Revisión general luego de 6 meses sin uso.");
        var bici5 = new Bicicleta("Merida", "Ride 200", "MR-RD200-55731", maria.Id, "Gris",
            "Bicicleta de ciudad, requiere ajuste de manubrio y asiento.");

        context.Bicicletas.AddRange(bici1, bici2, bici3, bici4, bici5);

        await context.SaveChangesAsync();

        var enSeisMeses = DateTime.Now.AddMonths(6);

        // ===== Reparaciones =====
        var rep1 = new ReparacionPreventiva("REP-2026-0001", bici1.Id, pedro.Id, 1500m, 800m, true, enSeisMeses);
        var rep2 = new ReparacionCorrectiva("REP-2026-0002", bici3.Id, luis.Id, 2000m, 1200m, true, SeveridadDanio.Alta);
        var rep3 = new ReparacionCorrectiva("REP-2026-0003", bici2.Id, pedro.Id, 1200m, 600m, false, SeveridadDanio.Media);
        var rep4 = new ReparacionPreventiva("REP-2026-0004", bici4.Id, ana.Id, 1800m, 300m, false, null);
        var rep5 = new ReparacionPreventiva("REP-2026-0005", bici5.Id, pedro.Id, 900m, 0m, true, enSeisMeses);
        var rep6 = new ReparacionCorrectiva("REP-2026-0006", bici1.Id, luis.Id, 2500m, 1500m, false, SeveridadDanio.Alta);

        context.Reparaciones.AddRange(rep1, rep2, rep3, rep4, rep5, rep6);

        // Se guarda para que las órdenes tengan Id antes de crear sus diagnósticos.
        await context.SaveChangesAsync();

        // Diagnóstico 1 y avance de estado hasta Entregada (cuenta como ingreso del mes).
        rep1.RegistrarDiagnostico(
            "Frenos traseros desgastados y cadena con exceso de suciedad.",
            "Cambio de pastillas y lubricación general. Próximo mantenimiento en 6 meses.",
            2300m);
        rep1.CambiarEstado(EstadoReparacion.EnReparacion);
        rep1.CambiarEstado(EstadoReparacion.Lista);
        rep1.CambiarEstado(EstadoReparacion.Entregada);

        // Diagnóstico 2: queda Lista (pendiente de entregar).
        rep2.RegistrarDiagnostico(
            "Rodamientos del pedalier desgastados.",
            "Cambio de pedalier bajo garantía del fabricante.",
            1200m);
        rep2.CambiarEstado(EstadoReparacion.EnReparacion);
        rep2.CambiarEstado(EstadoReparacion.Lista);

        // Diagnóstico 3: en reparación.
        rep3.RegistrarDiagnostico(
            "Desajuste de cambios delanteros.",
            "Ajuste de desviador y tensado de cables.",
            900m);
        rep3.CambiarEstado(EstadoReparacion.EnReparacion);

        // Diagnóstico 4: se queda en diagnóstico.
        rep4.RegistrarDiagnostico(
            "Bicicleta con baja presión en neumáticos y frenos flojos.",
            "Revisión general y calibración.",
            500m);

        // Diagnóstico 5 y entrega (segundo ingreso del mes).
        rep6.RegistrarDiagnostico(
            "Amortiguador delantero con fuga de aceite.",
            "Reemplazo de sellos y aceite.",
            2800m);
        rep6.CambiarEstado(EstadoReparacion.EnReparacion);
        rep6.CambiarEstado(EstadoReparacion.Lista);
        rep6.CambiarEstado(EstadoReparacion.Entregada);

        // rep5 permanece en estado Recibida (sin diagnóstico), como nueva orden recién ingresada.

        await context.SaveChangesAsync();
    }
}
