namespace TallerBicicletas.Domain.Entities;

/// <summary>
/// Cliente del taller. Hereda de <see cref="Persona"/>.
/// Un cliente puede tener varias bicicletas (relación 1:N).
/// </summary>
public class Cliente : Persona
{
    /// <summary>Bicicletas que pertenecen a este cliente.</summary>
    public ICollection<Bicicleta> Bicicletas { get; private set; } = new List<Bicicleta>();

    /// <summary>Constructor requerido por Entity Framework Core.</summary>
    protected Cliente()
    {
    }

    /// <summary>
    /// Crea un cliente validando nombre y apellido (obligatorios).
    /// </summary>
    public Cliente(string nombre, string apellido, string? telefono = null, string? email = null, string? direccion = null)
        : base(nombre, apellido, telefono, email, direccion)
    {
    }

    /// <summary>Descripción propia de un cliente (POLIMORFISMO).</summary>
    public override string ObtenerResumen()
        => $"Cliente #{Id}: {NombreCompleto} — {Bicicletas.Count} bicicleta(s). Tel: {Telefono ?? "N/D"}";

    /// <summary>Asocia una bicicleta a este cliente.</summary>
    public void AgregarBicicleta(Bicicleta bicicleta)
    {
        ArgumentNullException.ThrowIfNull(bicicleta);

        if (Bicicletas.Contains(bicicleta))
            return;

        Bicicletas.Add(bicicleta);
    }
}
