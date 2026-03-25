using CatalogService.Api.Common;
using CatalogService.Api.Dtos;

namespace CatalogService.Api.Services;

public interface ITipoServicioService
{
    Task<ApiResponse<List<TipoServicioDto>>> GetAllAsync(long? subcategoriaId, CancellationToken ct);
    Task<ApiResponse<TipoServicioDto>> GetByIdAsync(long id, CancellationToken ct);
    Task<ApiResponse<TipoServicioDto>> CreateAsync(CreateTipoServicioRequest request, CancellationToken ct);
    Task<ApiResponse<TipoServicioDto>> UpdateAsync(long id, UpdateTipoServicioRequest request, CancellationToken ct);
    Task<ApiResponse<object?>> DeleteAsync(long id, CancellationToken ct);
}

