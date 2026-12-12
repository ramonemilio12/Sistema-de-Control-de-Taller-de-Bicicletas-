using TallerBicicletas.Domain.Entities;
using TallerBicicletas.Domain.Exceptions;
using Xunit;

namespace TallerBicicletas.Tests;

/// <summary>
/// Pruebas de la jerarquía <see cref="Persona"/>.
/// Verifican HERENCIA (Cliente y Tecnico derivan de Persona),
/// POLIMORFISMO (<see cref="Persona.ObtenerResumen"/>) y las validaciones
/// aplicadas en los constructores.
/// </summary>
public class PersonaTests
{
    // ------------------------------------------------------------------
    // Cliente
    // ------------------------------------------------------------------

    [Fact]
    public void Cliente_ConDatosValidos_RecortaLosEspaciosYCalculaElNombreCompleto()
    {
        var cliente = new Cliente("  Ana ", "  Gómez ", "809-555-0001", "ana@correo.com");

        Assert.Equal("Ana", cliente.Nombre);
        Assert.Equal("Gómez", cliente.Apellido);
        Assert.Equal("Ana Gómez", cliente.NombreCompleto);
        Assert.Equal("809-555-0001", cliente.Telefono);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Cliente_SinNombre_LanzaDomainException(string? nombre)
    {
        Assert.Throws<DomainException>(() => new Cliente(nombre!, "Gómez"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Cliente_SinApellido_LanzaDomainException(string? apellido)
    {
        Assert.Throws<DomainException>(() => new Cliente("Ana", apellido!));
    }

    [Fact]
    public void Cliente_AgregarBicicleta_IncrementaElContadorYNoDuplicaRepetidas()
    {
        var cliente = new Cliente("Ana", "Gómez");
        var bici = new Bicicleta("Trek", "Marlin 5", "SN-001", clienteId: 1);

        cliente.AgregarBicicleta(bici);
        cliente.AgregarBicicleta(bici);

        Assert.Single(cliente.Bicicletas);
        Assert.Contains("1 bicicleta(s)", cliente.ObtenerResumen());
    }

    // ------------------------------------------------------------------
    // Tecnico
    // ------------------------------------------------------------------

    [Fact]
    public void Tecnico_Nuevo_QuedaActivoPorDefecto()
    {
        var tecnico = new Tecnico("Luis", "Pérez", "Frenos y transmisión");

        Assert.True(tecnico.Activo);
        Assert.Equal("Frenos y transmisión", tecnico.Especialidad);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Tecnico_SinEspecialidad_LanzaDomainException(string? especialidad)
    {
        Assert.Throws<DomainException>(() => new Tecnico("Luis", "Pérez", especialidad!));
    }

    [Fact]
    public void Tecnico_DesactivarYActivar_CambiaElEstado()
    {
        var tecnico = new Tecnico("Luis", "Pérez", "Suspensión");

        tecnico.Desactivar();
        Assert.False(tecnico.Activo);

        tecnico.Activar();
        Assert.True(tecnico.Activo);
    }

    [Fact]
    public void Tecnico_CambiarEspecialidadVacia_LanzaDomainException()
    {
        var tecnico = new Tecnico("Luis", "Pérez", "Frenos");

        Assert.Throws<DomainException>(() => tecnico.CambiarEspecialidad("  "));
    }

    // ------------------------------------------------------------------
    // Polimorfismo a través de la clase base abstracta Persona
    // ------------------------------------------------------------------

    [Fact]
    public void ObtenerResumen_EsPolimorfico_EntreClienteYTecnico()
    {
        Persona cliente = new Cliente("Ana", "Gómez");
        Persona tecnico = new Tecnico("Luis", "Pérez", "Frenos");

        Assert.StartsWith("Cliente #", cliente.ObtenerResumen());
        Assert.StartsWith("Técnico #", tecnico.ObtenerResumen());
        Assert.Contains("Activo", tecnico.ObtenerResumen());
    }
}
