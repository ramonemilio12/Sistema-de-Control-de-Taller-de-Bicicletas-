using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Enums;
using TallerBicicletas.Domain.Exceptions;
using Xunit;

namespace TallerBicicletas.Tests;

/// <summary>
/// Pruebas de <see cref="Bicicleta"/>: validaciones del constructor,
/// resumen textual e historial de reparaciones activas.
/// </summary>
public class BicicletaTests
{
    [Fact]
    public void Bicicleta_ConDatosValidos_RecortaLosEspacios()
    {
        var bici = new Bicicleta("  Trek ", "  Marlin 5 ", " SN-001 ", clienteId: 1);

        Assert.Equal("Trek", bici.Marca);
        Assert.Equal("Marlin 5", bici.Modelo);
        Assert.Equal("SN-001", bici.NumeroSerie);
        Assert.Equal(1, bici.ClienteId);
        Assert.Equal("Trek Marlin 5 — Serie: SN-001", bici.ObtenerResumen());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Bicicleta_SinMarca_LanzaDomainException(string? marca)
    {
        Assert.Throws<DomainException>(() => new Bicicleta(marca!, "Marlin 5", "SN-001", 1));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Bicicleta_SinModelo_LanzaDomainException(string? modelo)
    {
        Assert.Throws<DomainException>(() => new Bicicleta("Trek", modelo!, "SN-001", 1));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Bicicleta_SinNumeroDeSerie_LanzaDomainException(string? serie)
    {
        Assert.Throws<DomainException>(() => new Bicicleta("Trek", "Marlin 5", serie!, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Bicicleta_ConClienteInvalido_LanzaDomainException(int clienteId)
    {
        Assert.Throws<DomainException>(() => new Bicicleta("Trek", "Marlin 5", "SN-001", clienteId));
    }

    [Fact]
    public void TieneReparacionActiva_EsVerdaderoConUnaOrdenSinCerrar()
    {
        var bici = new Bicicleta("Trek", "Marlin 5", "SN-001", clienteId: 1);
        var reparacion = new ReparacionPreventiva("REP-2026-0001", bicicletaId: 1, tecnicoId: 1, 1000m, 500m);

        bici.Reparaciones.Add(reparacion);

        Assert.True(bici.TieneReparacionActiva());
    }

    [Fact]
    public void TieneReparacionActiva_EsFalsoCuandoLaOrdenSeEntrego()
    {
        var bici = new Bicicleta("Trek", "Marlin 5", "SN-001", clienteId: 1);
        var reparacion = new ReparacionPreventiva("REP-2026-0001", bicicletaId: 1, tecnicoId: 1, 1000m, 500m);
        reparacion.CambiarEstado(EstadoReparacion.EnDiagnostico);
        reparacion.CambiarEstado(EstadoReparacion.EnReparacion);
        reparacion.CambiarEstado(EstadoReparacion.Lista);
        reparacion.CambiarEstado(EstadoReparacion.Entregada);

        bici.Reparaciones.Add(reparacion);

        Assert.False(bici.TieneReparacionActiva());
    }

    [Fact]
    public void TieneReparacionActiva_EsFalsoCuandoLaOrdenSeCancelo()
    {
        var bici = new Bicicleta("Trek", "Marlin 5", "SN-001", clienteId: 1);
        var reparacion = new ReparacionPreventiva("REP-2026-0001", bicicletaId: 1, tecnicoId: 1, 1000m, 500m);
        reparacion.CambiarEstado(EstadoReparacion.Cancelada);

        bici.Reparaciones.Add(reparacion);

        Assert.False(bici.TieneReparacionActiva());
    }

    [Fact]
    public void ActualizarDatos_ConClienteInvalido_LanzaDomainException()
    {
        var bici = new Bicicleta("Trek", "Marlin 5", "SN-001", clienteId: 1);

        Assert.Throws<DomainException>(() => bici.ActualizarDatos("Trek", "Marlin 5", "SN-001", null, null, 0));
    }
}
