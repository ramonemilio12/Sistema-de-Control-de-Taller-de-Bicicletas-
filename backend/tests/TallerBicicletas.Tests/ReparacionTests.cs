using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Enums;
using TallerBicicletas.Domain.Exceptions;
using Xunit;

namespace TallerBicicletas.Tests;

/// <summary>
/// Pruebas de las órdenes de reparación.
/// Cubren POLIMORFISMO en <see cref="Reparacion.CalcularCostoTotal()"/>,
/// SOBRECARGA en <c>CalcularCostoTotal(decimal)</c>, las transiciones del
/// ciclo de vida (RN-06/RN-09) y las validaciones del negocio.
/// </summary>
public class ReparacionTests
{
    /// <summary>Crea una reparación preventiva estándar para las pruebas.</summary>
    private static ReparacionPreventiva NuevaPreventiva(
        decimal manoDeObra = 1000m, decimal piezas = 500m, bool revisionCompleta = true)
        => new("REP-2026-0001", bicicletaId: 1, tecnicoId: 1, manoDeObra, piezas, revisionCompleta);

    // ------------------------------------------------------------------
    // Polimorfismo: cada subclase calcula el costo a su manera
    // ------------------------------------------------------------------

    [Fact]
    public void Preventiva_ConRevisionCompleta_AplicaDescuentoDel10PorCientoSobreLaManoDeObra()
    {
        var reparacion = NuevaPreventiva(manoDeObra: 1000m, piezas: 500m, revisionCompleta: true);

        // 1000 + 500 = 1500; menos 10 % de 1000 = 100  ->  1400
        Assert.Equal(1400m, reparacion.CalcularCostoTotal());
    }

    [Fact]
    public void Preventiva_SinRevisionCompleta_NoAplicaDescuento()
    {
        var reparacion = NuevaPreventiva(manoDeObra: 1000m, piezas: 500m, revisionCompleta: false);

        Assert.Equal(1500m, reparacion.CalcularCostoTotal());
    }

    [Fact]
    public void Correctiva_SinGarantia_CobraManoDeObraYPiezas()
    {
        var reparacion = new ReparacionCorrectiva("REP-2026-0002", bicicletaId: 1, tecnicoId: 1,
            manoDeObra: 800m, costoPiezas: 200m, esGarantia: false);

        Assert.Equal(1000m, reparacion.CalcularCostoTotal());
    }

    [Fact]
    public void Correctiva_EnGarantia_NoCobraLaManoDeObra()
    {
        var reparacion = new ReparacionCorrectiva("REP-2026-0003", bicicletaId: 1, tecnicoId: 1,
            manoDeObra: 800m, costoPiezas: 200m, esGarantia: true);

        Assert.Equal(200m, reparacion.CalcularCostoTotal());
        Assert.Equal(SeveridadDanio.Media, reparacion.Severidad);
    }

    [Fact]
    public void CalcularCostoTotal_SeResuelveDeFormaPolimorficaEnUnaColeccionDeReparaciones()
    {
        var reparaciones = new List<Reparacion>
        {
            NuevaPreventiva(manoDeObra: 1000m, piezas: 500m, revisionCompleta: true), // 1400
            new ReparacionCorrectiva("REP-2026-0004", 1, 1, 800m, 200m, esGarantia: true) // 200
        };

        var total = reparaciones.Sum(r => r.CalcularCostoTotal());

        Assert.Equal(1600m, total);
    }

    // ------------------------------------------------------------------
    // Sobrecarga: CalcularCostoTotal(decimal descuento)
    // ------------------------------------------------------------------

    [Fact]
    public void Sobrecarga_CalcularCostoTotal_AplicaElDescuentoIndicado()
    {
        var reparacion = NuevaPreventiva(manoDeObra: 1000m, piezas: 500m, revisionCompleta: true);

        // total base 1400; con 10 % de descuento -> 1260
        Assert.Equal(1260m, reparacion.CalcularCostoTotal(0.10m));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    public void Sobrecarga_CalcularCostoTotal_ConDescuentoFueraDeRango_LanzaDomainException(decimal descuento)
    {
        var reparacion = NuevaPreventiva();

        Assert.Throws<DomainException>(() => reparacion.CalcularCostoTotal(descuento));
    }

    // ------------------------------------------------------------------
    // Transiciones de estado (RN-06 y RN-09)
    // ------------------------------------------------------------------

    [Fact]
    public void TodaOrdenNaceEnEstadoRecibida()
    {
        var reparacion = NuevaPreventiva();

        Assert.Equal(EstadoReparacion.Recibida, reparacion.Estado);
        Assert.False(reparacion.EstaCerrada);
    }

    [Fact]
    public void PuedeTransicionarA_ReflejaElFlujoPermitido()
    {
        var reparacion = NuevaPreventiva();

        Assert.True(reparacion.PuedeTransicionarA(EstadoReparacion.EnDiagnostico));
        Assert.True(reparacion.PuedeTransicionarA(EstadoReparacion.Cancelada));
        Assert.False(reparacion.PuedeTransicionarA(EstadoReparacion.Entregada));
    }

    [Fact]
    public void CambiarEstado_ConTransicionNoPermitida_LanzaDomainException()
    {
        var reparacion = NuevaPreventiva();

        Assert.Throws<DomainException>(() => reparacion.CambiarEstado(EstadoReparacion.EnReparacion));
    }

    [Fact]
    public void CambiarEstado_AlMismoEstado_NoHaceNada()
    {
        var reparacion = NuevaPreventiva();

        reparacion.CambiarEstado(EstadoReparacion.Recibida);

        Assert.Equal(EstadoReparacion.Recibida, reparacion.Estado);
    }

    [Fact]
    public void CambiarEstado_AlEntregar_FijaLaFechaDeEntregaYQuedaCerrada()
    {
        var reparacion = NuevaPreventiva();

        reparacion.CambiarEstado(EstadoReparacion.EnDiagnostico);
        reparacion.CambiarEstado(EstadoReparacion.EnReparacion);
        reparacion.CambiarEstado(EstadoReparacion.Lista);
        reparacion.CambiarEstado(EstadoReparacion.Entregada);

        Assert.Equal(EstadoReparacion.Entregada, reparacion.Estado);
        Assert.NotNull(reparacion.FechaEntrega);
        Assert.True(reparacion.EstaCerrada);
    }

    [Fact]
    public void UnaOrdenCerrada_NoAdmiteMasTransiciones()
    {
        var reparacion = NuevaPreventiva();
        reparacion.CambiarEstado(EstadoReparacion.Cancelada);

        Assert.Throws<DomainException>(() => reparacion.CambiarEstado(EstadoReparacion.EnDiagnostico));
    }

    // ------------------------------------------------------------------
    // Costos y diagnóstico (RN-08)
    // ------------------------------------------------------------------

    [Fact]
    public void RegistrarCostos_ConMontosNegativos_LanzaDomainException()
    {
        var reparacion = NuevaPreventiva();

        Assert.Throws<DomainException>(() => reparacion.RegistrarCostos(-1m, 100m));
    }

    [Fact]
    public void RegistrarCostos_EnUnaOrdenCerrada_LanzaDomainException()
    {
        var reparacion = NuevaPreventiva();
        reparacion.CambiarEstado(EstadoReparacion.Cancelada);

        Assert.Throws<DomainException>(() => reparacion.RegistrarCostos(100m, 100m));
    }

    [Fact]
    public void RegistrarDiagnostico_DesdeRecibida_CreaElDiagnosticoYAvanceAEnDiagnostico()
    {
        var reparacion = NuevaPreventiva();

        reparacion.RegistrarDiagnostico("Pastillas de freno gastadas", "Revisar cables", 500m);

        Assert.Equal(EstadoReparacion.EnDiagnostico, reparacion.Estado);
        Assert.NotNull(reparacion.Diagnostico);
        Assert.Equal(500m, reparacion.Diagnostico!.CostoEstimado);
        Assert.Equal("Pastillas de freno gastadas", reparacion.Diagnostico.Descripcion);
    }

    [Fact]
    public void RegistrarDiagnostico_EnUnaOrdenCerrada_LanzaDomainException()
    {
        var reparacion = NuevaPreventiva();
        reparacion.CambiarEstado(EstadoReparacion.Cancelada);

        Assert.Throws<DomainException>(() => reparacion.RegistrarDiagnostico("x", null, 100m));
    }

    [Fact]
    public void Diagnostico_ConDescripcionVacia_LanzaDomainException()
    {
        Assert.Throws<DomainException>(() => new Diagnostico(1, "   ", null, 100m));
    }

    [Fact]
    public void Diagnostico_ConCostoEstimadoNegativo_LanzaDomainException()
    {
        Assert.Throws<DomainException>(() => new Diagnostico(1, "Descripción", null, -5m));
    }

    [Fact]
    public void AsignarTecnico_ConTecnicoInvalido_LanzaDomainException()
    {
        var reparacion = NuevaPreventiva();

        Assert.Throws<DomainException>(() => reparacion.AsignarTecnico(0));
    }

    // ------------------------------------------------------------------
    // Validaciones del constructor base
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Reparacion_SinNumeroDeOrden_LanzaDomainException(string? numeroOrden)
    {
        Assert.Throws<DomainException>(() =>
            new ReparacionPreventiva(numeroOrden!, bicicletaId: 1, tecnicoId: 1, 100m, 100m));
    }

    [Fact]
    public void Reparacion_ConBicicletaInvalida_LanzaDomainException()
    {
        Assert.Throws<DomainException>(() => new ReparacionPreventiva("REP-1", 0, 1, 100m, 100m));
    }

    [Fact]
    public void Reparacion_ConTecnicoInvalido_LanzaDomainException()
    {
        Assert.Throws<DomainException>(() => new ReparacionPreventiva("REP-1", 1, 0, 100m, 100m));
    }

    [Fact]
    public void Reparacion_ConManoDeObraNegativa_LanzaDomainException()
    {
        Assert.Throws<DomainException>(() => new ReparacionPreventiva("REP-1", 1, 1, -1m, 100m));
    }

    [Fact]
    public void Reparacion_ConCostoDePiezasNegativo_LanzaDomainException()
    {
        Assert.Throws<DomainException>(() => new ReparacionPreventiva("REP-1", 1, 1, 100m, -1m));
    }

    [Fact]
    public void ElTipoSeDerivaDeLaSubclaseConcreta()
    {
        Assert.Equal(TipoReparacion.Preventiva, NuevaPreventiva().Tipo);
        Assert.Equal(TipoReparacion.Correctiva,
            new ReparacionCorrectiva("REP-1", 1, 1, 100m, 100m).Tipo);
    }
}
