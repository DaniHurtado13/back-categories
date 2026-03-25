using CatalogService.Api.Common;
using CatalogService.Api.Dtos;

namespace CatalogService.Api.Services;

public interface ISubcategoriaService
{
    Task<ApiResponse<List<SubcategoriaDto>>> GetAllAsync(long? categoriaId, CancellationToken ct);
    Task<ApiResponse<SubcategoriaDto>> GetByIdAsync(long id, CancellationToken ct);
    Task<ApiResponse<SubcategoriaDto>> CreateAsync(CreateSubcategoriaRequest request, CancellationToken ct);
    Task<ApiResponse<SubcategoriaDto>> UpdateAsync(long id, UpdateSubcategoriaRequest request, CancellationToken ct);
    Task<ApiResponse<object?>> DeleteAsync(long id, CancellationToken ct);
}

