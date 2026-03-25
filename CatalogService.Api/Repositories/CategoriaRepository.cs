using CatalogService.Api.Data;
using CatalogService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Api.Repositories;

public sealed class CategoriaRepository(AppDbContext db) : ICategoriaRepository
{
    public Task<List<Categoria>> GetAllAsync(CancellationToken ct) =>
        db.Categorias.AsNoTracking().OrderBy(x => x.Nombre).ToListAsync(ct);

    public Task<Categoria?> GetByIdAsync(long id, CancellationToken ct) =>
        db.Categorias.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<Categoria?> GetByNombreAsync(string nombre, CancellationToken ct) =>
        db.Categorias.FirstOrDefaultAsync(x => x.Nombre == nombre, ct);

    public Task<bool> ExistsAsync(long id, CancellationToken ct) =>
        db.Categorias.AnyAsync(x => x.Id == id, ct);

    public Task<bool> HasSubcategoriasAsync(long id, CancellationToken ct) =>
        db.Subcategorias.AnyAsync(x => x.CategoriaId == id, ct);

    public async Task AddAsync(Categoria categoria, CancellationToken ct)
    {
        db.Categorias.Add(categoria);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Categoria categoria, CancellationToken ct)
    {
        db.Categorias.Update(categoria);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Categoria categoria, CancellationToken ct)
    {
        db.Categorias.Remove(categoria);
        await db.SaveChangesAsync(ct);
    }
}

