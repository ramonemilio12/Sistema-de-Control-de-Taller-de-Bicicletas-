using System.ComponentModel.DataAnnotations;
using TallerBicicletas.Domain.Enums;

namespace TallerBicicletas.Application.DTOs;

/// <summary>Datos del diagnóstico asociado a una orden (relación 1:1).</summary>
public record DiagnosticoDto(
    int Id,
    string Descripcion,
    string? Recomendaciones,
    decimal CostoEstimado,
    DateTime FechaDiagnostico);

/// <summary>Resumen de una orden de reparación para listados y dashboard.</summary>
public record ReparacionDto(
    int Id,
    string NumeroOrden,
    TipoReparacion Tipo,
    EstadoReparacion Estado,
    DateTime FechaRecepcion,
    DateTime? FechaEntrega,
    decimal ManoDeObra,
    decimal CostoPiezas,
    decimal CostoTotal,
    int BicicletaId,
    string BicicletaResumen,
    int ClienteId,
    string ClienteNombre,
    int TecnicoId,
    string TecnicoNombre,
    bool TieneDiagnostico);

/// <summary>Detalle completo de una orden, incluyendo datos propios del subtipo.</summary>
public record ReparacionDetalleDto(
    int Id,
    string NumeroOrden,
    TipoReparacion Tipo,
    EstadoReparacion Estado,
    DateTime FechaRecepcion,
    DateTime? FechaEntrega,
    decimal ManoDeObra,
    decimal CostoPiezas,
    decimal CostoTotal,
    int BicicletaId,
    string BicicletaResumen,
    string BicicletaNumeroSerie,
    int ClienteId,
    string ClienteNombre,
    int TecnicoId,
    string TecnicoNombre,
    string TecnicoEspecialidad,
    bool? RevisionCompleta,
    DateTime? ProximoMantenimiento,
    bool? EsGarantia,
    SeveridadDanio? Severidad,
    DiagnosticoDto? Diagnostico);

/// <summary>Datos requeridos para crear una orden de reparación (RF-13).</summary>
public class CrearReparacionRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una bicicleta válida.")]
    public int BicicletaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un técnico válido.")]
    public int TecnicoId { get; set; }

    /// <summary>Tipo de reparación; determina la subclase concreta que se crea (RN-16).</summary>
    public TipoReparacion Tipo { get; set; }

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "La mano de obra no puede ser negativa.")]
    public decimal ManoDeObra { get; set; }

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "El costo de piezas no puede ser negativo.")]
    public decimal CostoPiezas { get; set; }

    /// <summary>Solo aplica a reparaciones preventivas (RN-17).</summary>
    public bool RevisionCompleta { get; set; } = true;

    /// <summary>Solo aplica a reparaciones preventivas.</summary>
    public DateTime? ProximoMantenimiento { get; set; }

    /// <summary>Solo aplica a reparaciones correctivas (RN-18).</summary>
    public bool EsGarantia { get; set; }

    /// <summary>Solo aplica a reparaciones correctivas.</summary>
    public SeveridadDanio Severidad { get; set; } = SeveridadDanio.Media;
}

/// <summary>Datos requeridos para registrar el diagnóstico (RF-15).</summary>
public class RegistrarDiagnosticoRequest
{
    [Required(ErrorMessage = "La descripción del diagnóstico es obligatoria.")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "La descripción debe tener entre 5 y 1000 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Las recomendaciones no pueden exceder 1000 caracteres.")]
    public string? Recomendaciones { get; set; }

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "El costo estimado no puede ser negativo.")]
    public decimal CostoEstimado { get; set; }
}

/// <summary>Datos requeridos para registrar mano de obra y piezas (RF-17).</summary>
public class ActualizarCostosRequest
{
    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "La mano de obra no puede ser negativa.")]
    public decimal ManoDeObra { get; set; }

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "El costo de piezas no puede ser negativo.")]
    public decimal CostoPiezas { get; set; }
}

/// <summary>Nuevo estado al que se desea mover la orden (RF-16).</summary>
public class CambiarEstadoRequest
{
    public EstadoReparacion NuevoEstado { get; set; }
}

/// <summary>Técnico que se asigna a la orden (RF-14).</summary>
public class AsignarTecnicoRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un técnico válido.")]
    public int TecnicoId { get; set; }
}

/// <summary>Filtros para buscar reparaciones (RF-20). Los campos nulos no se aplican.</summary>
public class FiltroReparacionRequest
{
    public int? ClienteId { get; set; }

    public EstadoReparacion? Estado { get; set; }

    public int? TecnicoId { get; set; }

    public DateTime? Desde { get; set; }

    public DateTime? Hasta { get; set; }
}
