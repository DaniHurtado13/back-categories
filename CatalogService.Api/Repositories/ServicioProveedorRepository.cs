using CatalogService.Api.Data;
using CatalogService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Api.Repositories;

public sealed class ServicioProveedorRepository(AppDbContext db) : IServicioProveedorRepository
{
    public Task<List<ServicioProveedor>> GetAllAsync(long? proveedorId, long? tipoServicioId, CancellationToken ct)
    {
        var query = db.ServiciosProveedor
            .AsNoTracking()
            .Include(x => x.TipoServicio)
            .AsQueryable();

        if (proveedorId is not null)
        {
            query = query.Where(x => x.ProveedorId == proveedorId);
        }

        if (tipoServicioId is not null)
        {
            query = query.Where(x => x.TipoServicioId == tipoServicioId);
        }

        return query
            .OrderByDescending(x => x.Estado)
            .ThenBy(x => x.TipoServicioId)
            .ToListAsync(ct);
    }

    public Task<ServicioProveedor?> GetByIdAsync(long id, CancellationToken ct) =>
        db.ServiciosProveedor
            .Include(x => x.TipoServicio)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<ServicioProveedor?> GetByUniqueAsync(long tipoServicioId, long proveedorId, CancellationToken ct) =>
        db.ServiciosProveedor.FirstOrDefaultAsync(x => x.TipoServicioId == tipoServicioId && x.ProveedorId == proveedorId, ct);

    public async Task AddAsync(ServicioProveedor servicioProveedor, CancellationToken ct)
    {
        db.ServiciosProveedor.Add(servicioProveedor);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(ServicioProveedor servicioProveedor, CancellationToken ct)
    {
        db.ServiciosProveedor.Update(servicioProveedor);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(ServicioProveedor servicioProveedor, CancellationToken ct)
    {
        db.ServiciosProveedor.Remove(servicioProveedor);
        await db.SaveChangesAsync(ct);
    }
}

