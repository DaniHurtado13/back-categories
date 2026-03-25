using CatalogService.Api.Common;
using CatalogService.Api.Dtos;

namespace CatalogService.Api.Services;

public interface IServicioProveedorService
{
    Task<ApiResponse<List<ServicioProveedorDto>>> GetAllAsync(long? proveedorId, long? tipoServicioId, CancellationToken ct);
    Task<ApiResponse<ServicioProveedorDto>> GetByIdAsync(long id, CancellationToken ct);
    Task<ApiResponse<ServicioProveedorDto>> CreateAsync(CreateServicioProveedorRequest request, CancellationToken ct);
    Task<ApiResponse<ServicioProveedorDto>> UpdateAsync(long id, UpdateServicioProveedorRequest request, CancellationToken ct);
    Task<ApiResponse<object?>> DeleteAsync(long id, CancellationToken ct);
}

