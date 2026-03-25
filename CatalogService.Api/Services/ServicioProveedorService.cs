using CatalogService.Api.Common;
using CatalogService.Api.Dtos;
using CatalogService.Api.Models;
using CatalogService.Api.Repositories;

namespace CatalogService.Api.Services;

public sealed class ServicioProveedorService(
    IServicioProveedorRepository repo,
    ITipoServicioRepository tipoServicioRepo) : IServicioProveedorService
{
    public async Task<ApiResponse<List<ServicioProveedorDto>>> GetAllAsync(long? proveedorId, long? tipoServicioId, CancellationToken ct)
    {
        var items = await repo.GetAllAsync(proveedorId, tipoServicioId, ct);
        var dtos = items.Select(ToDto).ToList();
        return ApiResponse<List<ServicioProveedorDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<ServicioProveedorDto>> GetByIdAsync(long id, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Servicio de proveedor no encontrado.");
        }

        return ApiResponse<ServicioProveedorDto>.Ok(ToDto(entity));
    }

    public async Task<ApiResponse<ServicioProveedorDto>> CreateAsync(CreateServicioProveedorRequest request, CancellationToken ct)
    {
        var tipoServicioExists = await tipoServicioRepo.ExistsAsync(request.TipoServicioId, ct);
        if (!tipoServicioExists)
        {
            throw new BadRequestException("No se puede crear el servicio de proveedor: el tipo de servicio no existe.");
        }

        var existing = await repo.GetByUniqueAsync(request.TipoServicioId, request.ProveedorId, ct);
        if (existing is not null)
        {
            throw new ConflictException("Ya existe el servicio para ese proveedor y tipo de servicio.");
        }

        var entity = new ServicioProveedor
        {
            TipoServicioId = request.TipoServicioId,
            ProveedorId = request.ProveedorId,
            PrecioBase = request.PrecioBase,
            Estado = true
        };

        await repo.AddAsync(entity, ct);
        var created = await repo.GetByIdAsync(entity.Id, ct) ?? entity;
        return ApiResponse<ServicioProveedorDto>.Ok(ToDto(created), "Servicio de proveedor creado.");
    }

    public async Task<ApiResponse<ServicioProveedorDto>> UpdateAsync(long id, UpdateServicioProveedorRequest request, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Servicio de proveedor no encontrado.");
        }

        entity.PrecioBase = request.PrecioBase;
        entity.Estado = request.Estado;

        await repo.UpdateAsync(entity, ct);
        return ApiResponse<ServicioProveedorDto>.Ok(ToDto(entity), "Servicio de proveedor actualizado.");
    }

    public async Task<ApiResponse<object?>> DeleteAsync(long id, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Servicio de proveedor no encontrado.");
        }

        await repo.DeleteAsync(entity, ct);
        return ApiResponse<object?>.Ok(null, "Servicio de proveedor eliminado.");
    }

    private static ServicioProveedorDto ToDto(ServicioProveedor entity) =>
        new(
            entity.Id,
            entity.TipoServicioId,
            entity.TipoServicio?.Nombre,
            entity.ProveedorId,
            entity.PrecioBase,
            entity.Estado,
            entity.FechaCreacion);
}

