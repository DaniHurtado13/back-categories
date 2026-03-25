namespace CatalogService.Api.Models;

public sealed class TipoServicio
{
    public long Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    public long SubcategoriaId { get; set; }
    public Subcategoria? Subcategoria { get; set; }

    public List<ServicioProveedor> ServiciosProveedor { get; set; } = [];
}

