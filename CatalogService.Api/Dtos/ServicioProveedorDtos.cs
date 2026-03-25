using System.ComponentModel.DataAnnotations;

namespace CatalogService.Api.Dtos;

public sealed record ServicioProveedorDto(
    long Id,
    long TipoServicioId,
    string? TipoServicioNombre,
    long ProveedorId,
    decimal PrecioBase,
    bool Estado,
    DateTime FechaCreacion);

public sealed class CreateServicioProveedorRequest
{
    [Required]
    public long TipoServicioId { get; set; }

    [Required]
    public long ProveedorId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal PrecioBase { get; set; }
}

public sealed class UpdateServicioProveedorRequest
{
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal PrecioBase { get; set; }

    [Required]
    public bool Estado { get; set; }
}

