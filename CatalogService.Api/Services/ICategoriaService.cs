using CatalogService.Api.Common;
using CatalogService.Api.Dtos;

namespace CatalogService.Api.Services;

public interface ICategoriaService
{
    Task<ApiResponse<List<CategoriaDto>>> GetAllAsync(CancellationToken ct);
    Task<ApiResponse<CategoriaDto>> GetByIdAsync(long id, CancellationToken ct);
    Task<ApiResponse<CategoriaDto>> CreateAsync(CreateCategoriaRequest request, CancellationToken ct);
    Task<ApiResponse<CategoriaDto>> UpdateAsync(long id, UpdateCategoriaRequest request, CancellationToken ct);
    Task<ApiResponse<object?>> DeleteAsync(long id, CancellationToken ct);
}

