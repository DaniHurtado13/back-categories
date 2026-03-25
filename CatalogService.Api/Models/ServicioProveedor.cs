namespace CatalogService.Api.Models;

public sealed class ServicioProveedor
{
    public long Id { get; set; }

    public long TipoServicioId { get; set; }
    public TipoServicio? TipoServicio { get; set; }

    public long ProveedorId { get; set; }

    public decimal PrecioBase { get; set; }
    public bool Estado { get; set; } = true;
    public DateTime FechaCreacion { get; set; }
}

