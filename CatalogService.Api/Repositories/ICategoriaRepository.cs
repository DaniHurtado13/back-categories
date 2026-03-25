using CatalogService.Api.Models;

namespace CatalogService.Api.Repositories;

public interface ICategoriaRepository
{
    Task<List<Categoria>> GetAllAsync(CancellationToken ct);
    Task<Categoria?> GetByIdAsync(long id, CancellationToken ct);
    Task<Categoria?> GetByNombreAsync(string nombre, CancellationToken ct);
    Task<bool> ExistsAsync(long id, CancellationToken ct);
    Task<bool> HasSubcategoriasAsync(long id, CancellationToken ct);
    Task AddAsync(Categoria categoria, CancellationToken ct);
    Task UpdateAsync(Categoria categoria, CancellationToken ct);
    Task DeleteAsync(Categoria categoria, CancellationToken ct);
}

