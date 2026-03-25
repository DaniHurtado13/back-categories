using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        var message = errors.Count > 0 ? string.Join(" | ", errors) : "Solicitud inválida.";
        return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(CatalogService.Api.Common.ApiResponse<object?>.Fail(message));
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "CatalogService.Api", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

builder.Services.Configure<CatalogService.Api.Common.JwtOptions>(builder.Configuration.GetSection("Jwt"));
var jwtOptions = builder.Configuration.GetSection("Jwt").Get<CatalogService.Api.Common.JwtOptions>()
                ?? new CatalogService.Api.Common.JwtOptions();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
        {
            OnChallenge = context =>
            {
                if (context.Response.HasStarted)
                {
                    return Task.CompletedTask;
                }

                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                return context.Response.WriteAsJsonAsync(CatalogService.Api.Common.ApiResponse<object?>.Fail("No autorizado."));
            },
            OnForbidden = context =>
            {
                if (context.Response.HasStarted)
                {
                    return Task.CompletedTask;
                }

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                return context.Response.WriteAsJsonAsync(CatalogService.Api.Common.ApiResponse<object?>.Fail("Prohibido."));
            }
        };

        options.TokenValidationParameters ??= new Microsoft.IdentityModel.Tokens.TokenValidationParameters();
        options.TokenValidationParameters.RoleClaimType = jwtOptions.RoleClaimType;

        if (!string.IsNullOrWhiteSpace(jwtOptions.Authority))
        {
            options.Authority = jwtOptions.Authority;
            options.Audience = jwtOptions.Audience;
            options.RequireHttpsMetadata = jwtOptions.RequireHttpsMetadata;
            return;
        }

        if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey) ||
            string.IsNullOrWhiteSpace(jwtOptions.Issuer) ||
            string.IsNullOrWhiteSpace(jwtOptions.Audience))
        {
            throw new InvalidOperationException("Configura Jwt.Authority o Jwt.Issuer/Jwt.Audience/Jwt.SigningKey en appsettings.json.");
        }

        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            RoleClaimType = jwtOptions.RoleClaimType
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("admin"));
});

builder.Services.AddDbContext<CatalogService.Api.Data.AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("Supabase");
    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<CatalogService.Api.Repositories.ICategoriaRepository, CatalogService.Api.Repositories.CategoriaRepository>();
builder.Services.AddScoped<CatalogService.Api.Repositories.ISubcategoriaRepository, CatalogService.Api.Repositories.SubcategoriaRepository>();
builder.Services.AddScoped<CatalogService.Api.Repositories.ITipoServicioRepository, CatalogService.Api.Repositories.TipoServicioRepository>();
builder.Services.AddScoped<CatalogService.Api.Repositories.IServicioProveedorRepository, CatalogService.Api.Repositories.ServicioProveedorRepository>();

builder.Services.AddScoped<CatalogService.Api.Services.ICategoriaService, CatalogService.Api.Services.CategoriaService>();
builder.Services.AddScoped<CatalogService.Api.Services.ISubcategoriaService, CatalogService.Api.Services.SubcategoriaService>();
builder.Services.AddScoped<CatalogService.Api.Services.ITipoServicioService, CatalogService.Api.Services.TipoServicioService>();
builder.Services.AddScoped<CatalogService.Api.Services.IServicioProveedorService, CatalogService.Api.Services.ServicioProveedorService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
        var ex = feature?.Error;

        var statusCode = ex is CatalogService.Api.Common.ApiException apiEx
            ? apiEx.StatusCode
            : StatusCodes.Status500InternalServerError;

        var message = ex is CatalogService.Api.Common.ApiException
            ? ex!.Message
            : "Error interno del servidor.";

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(CatalogService.Api.Common.ApiResponse<object?>.Fail(message));
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
