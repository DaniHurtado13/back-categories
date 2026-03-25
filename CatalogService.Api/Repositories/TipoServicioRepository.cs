using CatalogService.Api.Data;
using CatalogService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Api.Repositories;

public sealed class TipoServicioRepository(AppDbContext db) : ITipoServicioRepository
{
    public Task<List<TipoServicio>> GetAllAsync(long? subcategoriaId, CancellationToken ct)
    {
        var query = db.TiposServicio.AsNoTracking().AsQueryable();
        if (subcategoriaId is not null)
        {
            query = query.Where(x => x.SubcategoriaId == subcategoriaId);
        }

        return query.OrderBy(x => x.Nombre).ToListAsync(ct);
    }

    public Task<TipoServicio?> GetByIdAsync(long id, CancellationToken ct) =>
        db.TiposServicio.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> ExistsAsync(long id, CancellationToken ct) =>
        db.TiposServicio.AnyAsync(x => x.Id == id, ct);

    public Task<bool> HasServiciosProveedorAsync(long id, CancellationToken ct) =>
        db.ServiciosProveedor.AnyAsync(x => x.TipoServicioId == id, ct);

    public async Task AddAsync(TipoServicio tipoServicio, CancellationToken ct)
    {
        db.TiposServicio.Add(tipoServicio);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(TipoServicio tipoServicio, CancellationToken ct)
    {
        db.TiposServicio.Update(tipoServicio);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(TipoServicio tipoServicio, CancellationToken ct)
    {
        db.TiposServicio.Remove(tipoServicio);
        await db.SaveChangesAsync(ct);
    }
}

