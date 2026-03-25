using CatalogService.Api.Models;

namespace CatalogService.Api.Repositories;

public interface ITipoServicioRepository
{
    Task<List<TipoServicio>> GetAllAsync(long? subcategoriaId, CancellationToken ct);
    Task<TipoServicio?> GetByIdAsync(long id, CancellationToken ct);
    Task<bool> ExistsAsync(long id, CancellationToken ct);
    Task<bool> HasServiciosProveedorAsync(long id, CancellationToken ct);
    Task AddAsync(TipoServicio tipoServicio, CancellationToken ct);
    Task UpdateAsync(TipoServicio tipoServicio, CancellationToken ct);
    Task DeleteAsync(TipoServicio tipoServicio, CancellationToken ct);
}

