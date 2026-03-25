using CatalogService.Api.Data;
using CatalogService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Api.Repositories;

public sealed class SubcategoriaRepository(AppDbContext db) : ISubcategoriaRepository
{
    public Task<List<Subcategoria>> GetAllAsync(long? categoriaId, CancellationToken ct)
    {
        var query = db.Subcategorias.AsNoTracking().AsQueryable();
        if (categoriaId is not null)
        {
            query = query.Where(x => x.CategoriaId == categoriaId);
        }

        return query.OrderBy(x => x.Nombre).ToListAsync(ct);
    }

    public Task<Subcategoria?> GetByIdAsync(long id, CancellationToken ct) =>
        db.Subcategorias.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> ExistsAsync(long id, CancellationToken ct) =>
        db.Subcategorias.AnyAsync(x => x.Id == id, ct);

    public Task<bool> HasTiposServicioAsync(long id, CancellationToken ct) =>
        db.TiposServicio.AnyAsync(x => x.SubcategoriaId == id, ct);

    public async Task AddAsync(Subcategoria subcategoria, CancellationToken ct)
    {
        db.Subcategorias.Add(subcategoria);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Subcategoria subcategoria, CancellationToken ct)
    {
        db.Subcategorias.Update(subcategoria);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Subcategoria subcategoria, CancellationToken ct)
    {
        db.Subcategorias.Remove(subcategoria);
        await db.SaveChangesAsync(ct);
    }
}

