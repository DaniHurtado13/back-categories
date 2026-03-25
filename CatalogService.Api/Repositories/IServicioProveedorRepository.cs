using CatalogService.Api.Models;

namespace CatalogService.Api.Repositories;

public interface IServicioProveedorRepository
{
    Task<List<ServicioProveedor>> GetAllAsync(long? proveedorId, long? tipoServicioId, CancellationToken ct);
    Task<ServicioProveedor?> GetByIdAsync(long id, CancellationToken ct);
    Task<ServicioProveedor?> GetByUniqueAsync(long tipoServicioId, long proveedorId, CancellationToken ct);
    Task AddAsync(ServicioProveedor servicioProveedor, CancellationToken ct);
    Task UpdateAsync(ServicioProveedor servicioProveedor, CancellationToken ct);
    Task DeleteAsync(ServicioProveedor servicioProveedor, CancellationToken ct);
}

