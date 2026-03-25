using System.ComponentModel.DataAnnotations;

namespace CatalogService.Api.Dtos;

public sealed record CategoriaDto(long Id, string Nombre, string? Descripcion);

public sealed class CreateCategoriaRequest
{
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }
}

public sealed class UpdateCategoriaRequest
{
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }
}

