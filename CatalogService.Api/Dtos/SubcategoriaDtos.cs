using System.ComponentModel.DataAnnotations;

namespace CatalogService.Api.Dtos;

public sealed record SubcategoriaDto(long Id, string Nombre, string? Descripcion, long CategoriaId);

public sealed class CreateSubcategoriaRequest
{
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Required]
    public long CategoriaId { get; set; }
}

public sealed class UpdateSubcategoriaRequest
{
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Required]
    public long CategoriaId { get; set; }
}

