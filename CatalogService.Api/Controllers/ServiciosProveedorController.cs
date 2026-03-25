using CatalogService.Api.Common;
using CatalogService.Api.Dtos;
using CatalogService.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Api.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/servicios-proveedor")]
public sealed class ServiciosProveedorController(IServicioProveedorService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ServicioProveedorDto>>), StatusCodes.Status200OK)]
    public Task<ApiResponse<List<ServicioProveedorDto>>> GetAll(
        [FromQuery] long? proveedorId,
        [FromQuery] long? tipoServicioId,
        CancellationToken ct) =>
        service.GetAllAsync(proveedorId, tipoServicioId, ct);

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<ServicioProveedorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    public Task<ApiResponse<ServicioProveedorDto>> GetById([FromRoute] long id, CancellationToken ct) =>
        service.GetByIdAsync(id, ct);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ServicioProveedorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status409Conflict)]
    public Task<ApiResponse<ServicioProveedorDto>> Create([FromBody] CreateServicioProveedorRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<ServicioProveedorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    public Task<ApiResponse<ServicioProveedorDto>> Update(
        [FromRoute] long id,
        [FromBody] UpdateServicioProveedorRequest request,
        CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    [HttpDelete("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    public Task<ApiResponse<object?>> Delete([FromRoute] long id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}

