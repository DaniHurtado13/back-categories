using CatalogService.Api.Models;

namespace CatalogService.Api.Repositories;

public interface ISubcategoriaRepository
{
    Task<List<Subcategoria>> GetAllAsync(long? categoriaId, CancellationToken ct);
    Task<Subcategoria?> GetByIdAsync(long id, CancellationToken ct);
    Task<bool> ExistsAsync(long id, CancellationToken ct);
    Task<bool> HasTiposServicioAsync(long id, CancellationToken ct);
    Task AddAsync(Subcategoria subcategoria, CancellationToken ct);
    Task UpdateAsync(Subcategoria subcategoria, CancellationToken ct);
    Task DeleteAsync(Subcategoria subcategoria, CancellationToken ct);
}

