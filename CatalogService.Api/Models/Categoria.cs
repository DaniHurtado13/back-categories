namespace CatalogService.Api.Models;

public sealed class Categoria
{
    public long Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    public List<Subcategoria> Subcategorias { get; set; } = [];
}

