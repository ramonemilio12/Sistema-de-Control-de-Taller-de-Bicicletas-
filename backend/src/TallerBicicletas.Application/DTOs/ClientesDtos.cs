using System.ComponentModel.DataAnnotations;

namespace TallerBicicletas.Application.DTOs;

/// <summary>Datos de un cliente que devuelve la API.</summary>
public record ClienteDto(
    int Id,
    string Nombre,
    string Apellido,
    string NombreCompleto,
    string? Telefono,
    string? Email,
    string? Direccion,
    DateTime FechaRegistro,
    int CantidadBicicletas);

/// <summary>Datos requeridos para registrar un cliente (RF-01).</summary>
public class CrearClienteRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El apellido debe tener entre 2 y 100 caracteres.")]
    public string Apellido { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres.")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
    [StringLength(150, ErrorMessage = "El correo no puede exceder 150 caracteres.")]
    public string? Email { get; set; }

    [StringLength(250, ErrorMessage = "La dirección no puede exceder 250 caracteres.")]
    public string? Direccion { get; set; }
}

/// <summary>Datos requeridos para editar un cliente existente (RF-03).</summary>
public class ActualizarClienteRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El apellido debe tener entre 2 y 100 caracteres.")]
    public string Apellido { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres.")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
    [StringLength(150, ErrorMessage = "El correo no puede exceder 150 caracteres.")]
    public string? Email { get; set; }

    [StringLength(250, ErrorMessage = "La dirección no puede exceder 250 caracteres.")]
    public string? Direccion { get; set; }
}
