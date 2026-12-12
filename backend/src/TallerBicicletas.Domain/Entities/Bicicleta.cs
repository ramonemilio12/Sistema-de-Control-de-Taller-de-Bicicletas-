using TallerBicicletas.Domain.Enums;
using TallerBicicletas.Domain.Exceptions;

namespace TallerBicicletas.Domain.Entities;

/// <summary>
/// Bicicleta registrada en el taller. Pertenece a un cliente y puede
/// acumular varias reparaciones a lo largo del tiempo (historial).
/// </summary>
public class Bicicleta
{
    public int Id { get; private set; }

    public string Marca { get; private set; } = string.Empty;

    public string Modelo { get; private set; } = string.Empty;

    public string? Color { get; private set; }

    /// <summary>Número de serie único que identifica físicamente la bicicleta.</summary>
    public string NumeroSerie { get; private set; } = string.Empty;

    public string? Descripcion { get; private set; }

    public DateTime FechaIngreso { get; private set; }

    public int ClienteId { get; private set; }

    public Cliente? Cliente { get; private set; }

    /// <summary>Historial de reparaciones de esta bicicleta.</summary>
    public ICollection<Reparacion> Reparaciones { get; private set; } = new List<Reparacion>();

    /// <summary>Constructor requerido por Entity Framework Core.</summary>
    protected Bicicleta()
    {
    }

    /// <summary>
    /// Crea una bicicleta validando marca, modelo y número de serie (obligatorios).
    /// </summary>
    public Bicicleta(string marca, string modelo, string numeroSerie, int clienteId,
        string? color = null, string? descripcion = null)
    {
        if (string.IsNullOrWhiteSpace(marca))
            throw new DomainException("La marca de la bicicleta es obligatoria.");
        if (string.IsNullOrWhiteSpace(modelo))
            throw new DomainException("El modelo de la bicicleta es obligatorio.");
        if (string.IsNullOrWhiteSpace(numeroSerie))
            throw new DomainException("El número de serie de la bicicleta es obligatorio.");
        if (clienteId <= 0)
            throw new DomainException("La bicicleta debe estar asociada a un cliente válido.");

        Marca = marca.Trim();
        Modelo = modelo.Trim();
        NumeroSerie = numeroSerie.Trim();
        ClienteId = clienteId;
        Color = color?.Trim();
        Descripcion = descripcion?.Trim();
        FechaIngreso = DateTime.Now;
    }

    /// <summary>Descripción corta de la bicicleta (por ejemplo para listados).</summary>
    public string ObtenerResumen()
        => $"{Marca} {Modelo} — Serie: {NumeroSerie}";

    /// <summary>
    /// Indica si la bicicleta tiene al menos una reparación sin cerrar
    /// (distinta de Entregada y Cancelada). Se usa para prohibir su eliminación.
    /// </summary>
    public bool TieneReparacionActiva()
        => Reparaciones.Any(r => r.Estado != EstadoReparacion.Entregada
                              && r.Estado != EstadoReparacion.Cancelada);

    /// <summary>Actualiza los datos editables de la bicicleta.</summary>
    public void ActualizarDatos(string marca, string modelo, string numeroSerie,
        string? color, string? descripcion, int clienteId)
    {
        if (string.IsNullOrWhiteSpace(marca))
            throw new DomainException("La marca de la bicicleta es obligatoria.");
        if (string.IsNullOrWhiteSpace(modelo))
            throw new DomainException("El modelo de la bicicleta es obligatorio.");
        if (string.IsNullOrWhiteSpace(numeroSerie))
            throw new DomainException("El número de serie de la bicicleta es obligatorio.");
        if (clienteId <= 0)
            throw new DomainException("La bicicleta debe estar asociada a un cliente válido.");

        Marca = marca.Trim();
        Modelo = modelo.Trim();
        NumeroSerie = numeroSerie.Trim();
        Color = color?.Trim();
        Descripcion = descripcion?.Trim();
        ClienteId = clienteId;
    }
}
