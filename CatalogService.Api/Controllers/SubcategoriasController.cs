using CatalogService.Api.Common;
using CatalogService.Api.Dtos;
using CatalogService.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Api.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/subcategorias")]
public sealed class SubcategoriasController(ISubcategoriaService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<SubcategoriaDto>>), StatusCodes.Status200OK)]
    public Task<ApiResponse<List<SubcategoriaDto>>> GetAll([FromQuery] long? categoriaId, CancellationToken ct) =>
        service.GetAllAsync(categoriaId, ct);

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<SubcategoriaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    public Task<ApiResponse<SubcategoriaDto>> GetById([FromRoute] long id, CancellationToken ct) =>
        service.GetByIdAsync(id, ct);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SubcategoriaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status400BadRequest)]
    public Task<ApiResponse<SubcategoriaDto>> Create([FromBody] CreateSubcategoriaRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<SubcategoriaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    public Task<ApiResponse<SubcategoriaDto>> Update([FromRoute] long id, [FromBody] UpdateSubcategoriaRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    [HttpDelete("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status409Conflict)]
    public Task<ApiResponse<object?>> Delete([FromRoute] long id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}

