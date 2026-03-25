namespace CatalogService.Api.Common;

public sealed class JwtOptions
{
    public string? Authority { get; set; }
    public bool RequireHttpsMetadata { get; set; } = true;
    public string? Issuer { get; set; }
    public string? Audience { get; set; }
    public string? SigningKey { get; set; }
    public string RoleClaimType { get; set; } = "role";
}

