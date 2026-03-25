using CatalogService.Api.Common;
using CatalogService.Api.Dtos;
using CatalogService.Api.Models;
using CatalogService.Api.Repositories;

namespace CatalogService.Api.Services;

public sealed class SubcategoriaService(
    ISubcategoriaRepository repo,
    ICategoriaRepository categoriaRepo) : ISubcategoriaService
{
    public async Task<ApiResponse<List<SubcategoriaDto>>> GetAllAsync(long? categoriaId, CancellationToken ct)
    {
        var items = await repo.GetAllAsync(categoriaId, ct);
        var dtos = items.Select(ToDto).ToList();
        return ApiResponse<List<SubcategoriaDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<SubcategoriaDto>> GetByIdAsync(long id, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Subcategoría no encontrada.");
        }

        return ApiResponse<SubcategoriaDto>.Ok(ToDto(entity));
    }

    public async Task<ApiResponse<SubcategoriaDto>> CreateAsync(CreateSubcategoriaRequest request, CancellationToken ct)
    {
        var categoriaExists = await categoriaRepo.ExistsAsync(request.CategoriaId, ct);
        if (!categoriaExists)
        {
            throw new BadRequestException("No se puede crear la subcategoría: la categoría no existe.");
        }

        var entity = new Subcategoria
        {
            Nombre = request.Nombre.Trim(),
            Descripcion = request.Descripcion,
            CategoriaId = request.CategoriaId
        };

        await repo.AddAsync(entity, ct);
        return ApiResponse<SubcategoriaDto>.Ok(ToDto(entity), "Subcategoría creada.");
    }

    public async Task<ApiResponse<SubcategoriaDto>> UpdateAsync(long id, UpdateSubcategoriaRequest request, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Subcategoría no encontrada.");
        }

        var categoriaExists = await categoriaRepo.ExistsAsync(request.CategoriaId, ct);
        if (!categoriaExists)
        {
            throw new BadRequestException("No se puede actualizar la subcategoría: la categoría no existe.");
        }

        entity.Nombre = request.Nombre.Trim();
        entity.Descripcion = request.Descripcion;
        entity.CategoriaId = request.CategoriaId;

        await repo.UpdateAsync(entity, ct);
        return ApiResponse<SubcategoriaDto>.Ok(ToDto(entity), "Subcategoría actualizada.");
    }

    public async Task<ApiResponse<object?>> DeleteAsync(long id, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Subcategoría no encontrada.");
        }

        var hasChildren = await repo.HasTiposServicioAsync(id, ct);
        if (hasChildren)
        {
            throw new ConflictException("No se puede eliminar la subcategoría porque tiene tipos de servicio asociados.");
        }

        await repo.DeleteAsync(entity, ct);
        return ApiResponse<object?>.Ok(null, "Subcategoría eliminada.");
    }

    private static SubcategoriaDto ToDto(Subcategoria entity) =>
        new(entity.Id, entity.Nombre, entity.Descripcion, entity.CategoriaId);
}

