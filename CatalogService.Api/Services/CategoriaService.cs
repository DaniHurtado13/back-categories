using CatalogService.Api.Common;
using CatalogService.Api.Dtos;
using CatalogService.Api.Models;
using CatalogService.Api.Repositories;

namespace CatalogService.Api.Services;

public sealed class CategoriaService(ICategoriaRepository repo) : ICategoriaService
{
    public async Task<ApiResponse<List<CategoriaDto>>> GetAllAsync(CancellationToken ct)
    {
        var items = await repo.GetAllAsync(ct);
        var dtos = items.Select(ToDto).ToList();
        return ApiResponse<List<CategoriaDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<CategoriaDto>> GetByIdAsync(long id, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Categoría no encontrada.");
        }

        return ApiResponse<CategoriaDto>.Ok(ToDto(entity));
    }

    public async Task<ApiResponse<CategoriaDto>> CreateAsync(CreateCategoriaRequest request, CancellationToken ct)
    {
        var existing = await repo.GetByNombreAsync(request.Nombre, ct);
        if (existing is not null)
        {
            throw new ConflictException("Ya existe una categoría con ese nombre.");
        }

        var entity = new Categoria
        {
            Nombre = request.Nombre.Trim(),
            Descripcion = request.Descripcion
        };

        await repo.AddAsync(entity, ct);
        return ApiResponse<CategoriaDto>.Ok(ToDto(entity), "Categoría creada.");
    }

    public async Task<ApiResponse<CategoriaDto>> UpdateAsync(long id, UpdateCategoriaRequest request, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Categoría no encontrada.");
        }

        var nombre = request.Nombre.Trim();
        var other = await repo.GetByNombreAsync(nombre, ct);
        if (other is not null && other.Id != id)
        {
            throw new ConflictException("Ya existe una categoría con ese nombre.");
        }

        entity.Nombre = nombre;
        entity.Descripcion = request.Descripcion;

        await repo.UpdateAsync(entity, ct);
        return ApiResponse<CategoriaDto>.Ok(ToDto(entity), "Categoría actualizada.");
    }

    public async Task<ApiResponse<object?>> DeleteAsync(long id, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null)
        {
            throw new NotFoundException("Categoría no encontrada.");
        }

        var hasChildren = await repo.HasSubcategoriasAsync(id, ct);
        if (hasChildren)
        {
            throw new ConflictException("No se puede eliminar la categoría porque tiene subcategorías asociadas.");
        }

        await repo.DeleteAsync(entity, ct);
        return ApiResponse<object?>.Ok(null, "Categoría eliminada.");
    }

    private static CategoriaDto ToDto(Categoria entity) =>
        new(entity.Id, entity.Nombre, entity.Descripcion);
}

