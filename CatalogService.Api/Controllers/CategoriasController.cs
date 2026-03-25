using CatalogService.Api.Common;
using CatalogService.Api.Dtos;
using CatalogService.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Api.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/categorias")]
public sealed class CategoriasController(ICategoriaService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<CategoriaDto>>), StatusCodes.Status200OK)]
    public Task<ApiResponse<List<CategoriaDto>>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<CategoriaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    public Task<ApiResponse<CategoriaDto>> GetById([FromRoute] long id, CancellationToken ct) =>
        service.GetByIdAsync(id, ct);

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CategoriaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status409Conflict)]
    public Task<ApiResponse<CategoriaDto>> Create([FromBody] CreateCategoriaRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<CategoriaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status409Conflict)]
    public Task<ApiResponse<CategoriaDto>> Update([FromRoute] long id, [FromBody] UpdateCategoriaRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    [HttpDelete("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status409Conflict)]
    public Task<ApiResponse<object?>> Delete([FromRoute] long id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}

