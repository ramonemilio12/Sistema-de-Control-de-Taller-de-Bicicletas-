using System.ComponentModel.DataAnnotations;

namespace TallerBicicletas.Application.DTOs;

/// <summary>Datos de una bicicleta que devuelve la API.</summary>
public record BicicletaDto(
    int Id,
    string Marca,
    string Modelo,
    string? Color,
    string NumeroSerie,
    string? Descripcion,
    DateTime FechaIngreso,
    int ClienteId,
    string ClienteNombre,
    string Resumen);

/// <summary>Datos requeridos para registrar una bicicleta (RF-05).</summary>
public class CrearBicicletaRequest
{
    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "La marca debe tener entre 2 y 50 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "El modelo debe tener entre 1 y 50 caracteres.")]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número de serie es obligatorio.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "El número de serie debe tener entre 3 y 50 caracteres.")]
    public string NumeroSerie { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un cliente válido.")]
    public int ClienteId { get; set; }

    [StringLength(20, ErrorMessage = "El color no puede exceder 20 caracteres.")]
    public string? Color { get; set; }

    [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres.")]
    public string? Descripcion { get; set; }
}

/// <summary>Datos requeridos para editar una bicicleta (RF-10).</summary>
public class ActualizarBicicletaRequest
{
    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "La marca debe tener entre 2 y 50 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "El modelo debe tener entre 1 y 50 caracteres.")]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número de serie es obligatorio.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "El número de serie debe tener entre 3 y 50 caracteres.")]
    public string NumeroSerie { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un cliente válido.")]
    public int ClienteId { get; set; }

    [StringLength(20, ErrorMessage = "El color no puede exceder 20 caracteres.")]
    public string? Color { get; set; }

    [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres.")]
    public string? Descripcion { get; set; }
}
