using CatalogService.Api.Common;
using CatalogService.Api.Dtos;
using CatalogService.Api.Models;
using CatalogService.Api.Repositories;

namespace CatalogService.Api.Services;

public sealed class TipoServicioService(
    ITipoServicioRepository repo,
    ISubcategoriaRepository subcategoriaRepo) : ITipoServicioService
{
    public async Task<ApiResponse<List<TipoServicioDto>>> GetAllAsync(long? subcategoriaId, CancellationToken ct)
    {
        var items = await repo.GetAllAsync(subcategoriaId, ct);
        var dtos = items.Select(ToDto).ToList();
        return ApiResponse<List<TipoServicioDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<TipoServicioDto>> GetByIdAsync(long id, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Tipo de servicio no encontrado.");
        }

        return ApiResponse<TipoServicioDto>.Ok(ToDto(entity));
    }

    public async Task<ApiResponse<TipoServicioDto>> CreateAsync(CreateTipoServicioRequest request, CancellationToken ct)
    {
        var subcategoriaExists = await subcategoriaRepo.ExistsAsync(request.SubcategoriaId, ct);
        if (!subcategoriaExists)
        {
            throw new BadRequestException("No se puede crear el tipo de servicio: la subcategoría no existe.");
        }

        var entity = new TipoServicio
        {
            Nombre = request.Nombre.Trim(),
            Descripcion = request.Descripcion,
            SubcategoriaId = request.SubcategoriaId
        };

        await repo.AddAsync(entity, ct);
        return ApiResponse<TipoServicioDto>.Ok(ToDto(entity), "Tipo de servicio creado.");
    }

    public async Task<ApiResponse<TipoServicioDto>> UpdateAsync(long id, UpdateTipoServicioRequest request, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Tipo de servicio no encontrado.");
        }

        var subcategoriaExists = await subcategoriaRepo.ExistsAsync(request.SubcategoriaId, ct);
        if (!subcategoriaExists)
        {
            throw new BadRequestException("No se puede actualizar el tipo de servicio: la subcategoría no existe.");
        }

        entity.Nombre = request.Nombre.Trim();
        entity.Descripcion = request.Descripcion;
        entity.SubcategoriaId = request.SubcategoriaId;

        await repo.UpdateAsync(entity, ct);
        return ApiResponse<TipoServicioDto>.Ok(ToDto(entity), "Tipo de servicio actualizado.");
    }

    public async Task<ApiResponse<object?>> DeleteAsync(long id, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Tipo de servicio no encontrado.");
        }

        var hasChildren = await repo.HasServiciosProveedorAsync(id, ct);
        if (hasChildren)
        {
            throw new ConflictException("No se puede eliminar el tipo de servicio porque está asociado a proveedores.");
        }

        await repo.DeleteAsync(entity, ct);
        return ApiResponse<object?>.Ok(null, "Tipo de servicio eliminado.");
    }

    private static TipoServicioDto ToDto(TipoServicio entity) =>
        new(entity.Id, entity.Nombre, entity.Descripcion, entity.SubcategoriaId);
}

