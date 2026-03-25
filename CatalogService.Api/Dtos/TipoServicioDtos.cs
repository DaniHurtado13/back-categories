using System.ComponentModel.DataAnnotations;

namespace CatalogService.Api.Dtos;

public sealed record TipoServicioDto(long Id, string Nombre, string? Descripcion, long SubcategoriaId);

public sealed class CreateTipoServicioRequest
{
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Required]
    public long SubcategoriaId { get; set; }
}

public sealed class UpdateTipoServicioRequest
{
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Required]
    public long SubcategoriaId { get; set; }
}

