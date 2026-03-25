namespace CatalogService.Api.Common;

public abstract class ApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public sealed class NotFoundException(string message) : ApiException(StatusCodes.Status404NotFound, message);

public sealed class ConflictException(string message) : ApiException(StatusCodes.Status409Conflict, message);

public sealed class BadRequestException(string message) : ApiException(StatusCodes.Status400BadRequest, message);

