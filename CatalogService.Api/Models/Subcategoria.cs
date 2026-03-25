namespace CatalogService.Api.Models;

public sealed class Subcategoria
{
    public long Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    public long CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public List<TipoServicio> TiposServicio { get; set; } = [];
}

