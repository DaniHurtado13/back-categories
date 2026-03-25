using CatalogService.Api.Common;
using CatalogService.Api.Dtos;
using CatalogService.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Api.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/tipos-servicio")]
public sealed class TiposServicioController(ITipoServicioService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<TipoServicioDto>>), StatusCodes.Status200OK)]
    public Task<ApiResponse<List<TipoServicioDto>>> GetAll([FromQuery] long? subcategoriaId, CancellationToken ct) =>
        service.GetAllAsync(subcategoriaId, ct);

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<TipoServicioDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    public Task<ApiResponse<TipoServicioDto>> GetById([FromRoute] long id, CancellationToken ct) =>
        service.GetByIdAsync(id, ct);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<TipoServicioDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status400BadRequest)]
    public Task<ApiResponse<TipoServicioDto>> Create([FromBody] CreateTipoServicioRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<TipoServicioDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    public Task<ApiResponse<TipoServicioDto>> Update([FromRoute] long id, [FromBody] UpdateTipoServicioRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    [HttpDelete("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status409Conflict)]
    public Task<ApiResponse<object?>> Delete([FromRoute] long id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}

