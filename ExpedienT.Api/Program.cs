using ExpedienT.Api.Configuration;
using ExpedienT.Api.Services;
using ExpedienT.Data.Connection;
using ExpedienT.Core.Interfaces;
using ExpedienT.Data.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configuración JWT
var jwtSettings = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "No se encontró la configuración JWT."
    );

if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey) ||
    Encoding.UTF8.GetByteCount(jwtSettings.SecretKey) < 32)
{
    throw new InvalidOperationException(
        "La clave JWT debe tener al menos 32 bytes."
    );
}

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt")
);

// Servicios
builder.Services.AddControllers();

// Configuración de la conexión a la base de datos
builder.Services.AddScoped<IDbConnectionFactory>(sp =>
{
    var configuration =
        sp.GetRequiredService<IConfiguration>();

    var connectionString =
        configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "No se encontró la cadena de conexión 'DefaultConnection'.");

    return new SqlConnectionFactory(connectionString);
});

// Repositorios
builder.Services.AddScoped<IExpedienteRepository, ExpedienteRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IDocumentoRepository, DocumentoRepository>();
builder.Services.AddScoped<IHistorialRepository, HistorialRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IInstitucionRepository, InstitucionRepository>();
builder.Services.AddScoped<INotificacionRepository, NotificacionRepository>();

// Servicios de almacenamiento
builder.Services.AddScoped<IArchivoStorageService, ArchivoStorageService>();

// Servicios de aplicación
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<InstitucionService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<NotificacionService>();

// Servicio de autenticación
builder.Services.AddScoped<TokenService>();

// Autenticación JWT
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        jwtSettings.SecretKey)
                ),

                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role
            };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();

                logger.LogError(
                    context.Exception,
                    "Error al validar el token JWT: {Mensaje}",
                    context.Exception.Message
                );

                return Task.CompletedTask;
            },

            OnChallenge = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();

                logger.LogWarning(
                    "JWT Challenge. Error: {Error}. Descripción: {Descripcion}",
                    context.Error,
                    context.ErrorDescription
                );

                return Task.CompletedTask;
            },

            OnMessageReceived = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();

                var tieneEncabezado = context.Request.Headers
                    .ContainsKey("Authorization");

                logger.LogInformation(
                    "Solicitud JWT recibida. Ruta: {Ruta}. Encabezado Authorization presente: {Presente}",
                    context.Request.Path,
                    tieneEncabezado
                );

                return Task.CompletedTask;
            }
        };
    });

// Autorización
builder.Services.AddAuthorization();

// Configuración OpenAPI
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer(
        (document, context, cancellationToken) =>
        {
            document.Components ??=
                new Microsoft.OpenApi.OpenApiComponents();

            document.Components.SecuritySchemes ??=
                new Dictionary<string,
                    Microsoft.OpenApi.IOpenApiSecurityScheme>();

            document.Components.SecuritySchemes["Bearer"] =
                new Microsoft.OpenApi.OpenApiSecurityScheme
                {
                    Type =
                        Microsoft.OpenApi.SecuritySchemeType.Http,

                    Scheme = "bearer",

                    BearerFormat = "JWT",

                    Description =
                        "Introduce el token JWT obtenido al iniciar sesión."
                };

            // Validación para evitar referencias nulas
            foreach (var path in document.Paths.Values)
            {
                if (path.Operations is not { } operaciones)
                    continue;

                foreach (var operacion in operaciones.Values)
                {
                    operacion.Security ??= [];

                    operacion.Security.Add(
                        new Microsoft.OpenApi.OpenApiSecurityRequirement
                        {
                            [new Microsoft.OpenApi.OpenApiSecuritySchemeReference(
                                "Bearer", document)] = []
                        }
                    );
                }
            }

            return Task.CompletedTask;
        });
});

var app = builder.Build();

// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "ExpedienT API v1"
        );
    });
}

// Redirección HTTPS
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

// Controladores
app.MapControllers();

// Ejecutar aplicación
app.Run();