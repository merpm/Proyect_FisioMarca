
using FisioMarca.Application.Features.Auth.Interfaces;
using FisioMarca.Application.Features.Auth.Services;
using FisioMarca.Application.Features.Catalog.Interfaces;
using FisioMarca.Application.Features.Catalog.Services;
using FisioMarca.Application.Features.Physiotherapists.Interfaces;
using FisioMarca.Application.Features.Physiotherapists.Services;
using FisioMarca.Application.Features.Agenda.Interfaces;
using FisioMarca.Application.Features.Agenda.Services;
using FisioMarca.Application.Features.Cart.Interfaces;
using FisioMarca.Application.Features.Cart.Services;
using FisioMarca.Application.Features.Appointments.Interfaces;
using FisioMarca.Application.Features.Appointments.Services;
using FisioMarca.Application.Features.Payments.Interfaces;
using FisioMarca.Application.Features.Payments.Services;
using FisioMarca.Infrastructure.Persistence.Repositories;
using FisioMarca.Infrastructure.Storage;
using FisioMarca.Infrastructure.Persistence.Generated.Context;
using FisioMarca.Infrastructure.Persistence.SqlServer;
using FisioMarca.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// 1. CONFIGURACION GENERAL
// =====================================================

builder.Services.AddControllers();

builder.Services.AddOpenApi(options =>
{
    // Registrar el esquema de autenticacion JWT.
    options.AddDocumentTransformer(
        (document, context, cancellationToken) =>
        {
            document.Components ??= new OpenApiComponents();

            document.Components.SecuritySchemes ??=
                new Dictionary<string, IOpenApiSecurityScheme>();

            document.Components.SecuritySchemes["Bearer"] =
                new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Ingrese solamente el Access Token JWT."
                };

            return Task.CompletedTask;
        });

    // Aplicar seguridad solamente a endpoints protegidos.
    options.AddOperationTransformer(
        (operation, context, cancellationToken) =>
        {
            var metadata = context.Description
                .ActionDescriptor.EndpointMetadata;

            var requiresAuthorization = metadata
                .OfType<IAuthorizeData>()
                .Any();

            var allowsAnonymous = metadata
                .OfType<IAllowAnonymous>()
                .Any();

            if (!requiresAuthorization || allowsAnonymous)
            {
                return Task.CompletedTask;
            }

            operation.Security ??= [];

            operation.Security.Add(
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        "Bearer",
                        context.Document!)] = []
                });

            return Task.CompletedTask;
        });
});



// =====================================================
// 2. CONEXION SQL SERVER
// =====================================================

var connectionString = builder.Configuration
    .GetConnectionString("FisioMarcaConnection")
    ?? throw new InvalidOperationException(
        "No se encontro la conexion FisioMarcaConnection.");

builder.Services.AddDbContext<FisioMarcaDbContext>(options =>
    options.UseSqlServer(connectionString));


// =====================================================
// 3. CONFIGURACION JWT
// =====================================================

var jwtSettings = builder.Configuration
    .GetSection(JwtSettings.SectionName)
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "No se encontro la configuracion JWT.");

if (string.IsNullOrWhiteSpace(jwtSettings.Issuer) ||
    string.IsNullOrWhiteSpace(jwtSettings.Audience) ||
    string.IsNullOrWhiteSpace(jwtSettings.SecretKey))
{
    throw new InvalidOperationException(
        "La configuracion JWT esta incompleta.");
}

if (jwtSettings.ExpirationMinutes <= 0)
{
    throw new InvalidOperationException(
        "La expiracion JWT debe ser mayor que cero.");
}

byte[] signingKey;

try
{
    signingKey = Convert.FromBase64String(jwtSettings.SecretKey);
}
catch (FormatException exception)
{
    throw new InvalidOperationException(
        "La SecretKey JWT debe tener formato Base64.",
        exception);
}

if (signingKey.Length < 32)
{
    throw new InvalidOperationException(
        "La clave JWT debe contener al menos 32 bytes.");
}

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection(JwtSettings.SectionName));


// =====================================================
// 4. AUTENTICACION JWT
// =====================================================

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,

                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(signingKey),

                NameClaimType = "name",
                RoleClaimType = "role",

                ClockSkew = TimeSpan.FromSeconds(30)
            };
    });

// ========================================
// MODULO FISIOTERAPEUTAS
// ========================================

builder.Services.AddScoped<
    IPhysiotherapistRepository,
    PhysiotherapistRepository>();

builder.Services.AddScoped<
    IPhysiotherapistService,
    PhysiotherapistService>();

// ========================================
// MODULO AGENDA
// ========================================

builder.Services.AddScoped<
    IAgendaRepository,
    AgendaRepository>();

builder.Services.AddScoped<
    IAgendaService,
    AgendaService>();

// ========================================
// MODULO CARRITO
// ========================================

builder.Services.AddScoped<
    ICartRepository,
    CartRepository>();

builder.Services.AddScoped<
    ICartService,
    CartService>();

// ========================================
// MODULO RESERVAS
// ========================================

builder.Services.AddScoped<
    IAppointmentRepository,
    AppointmentRepository>();

builder.Services.AddScoped<
    IAppointmentService,
    AppointmentService>();

// ========================================
// MODULO PAGOS
// ========================================

// Pagos del paciente
builder.Services.AddScoped<
    IPaymentRepository,
    PaymentRepository>();

builder.Services.AddScoped<
    IPaymentService,
    PaymentService>();

// Almacenamiento privado de comprobantes
builder.Services.AddScoped<
    IPaymentProofStorage,
    PaymentProofStorage>();

// Pagos administrativos
builder.Services.AddScoped<
    IAdminPaymentRepository,
    AdminPaymentRepository>();

builder.Services.AddScoped<
    IAdminPaymentService,
    AdminPaymentService>();


// =====================================================
// 5. AUTORIZACION
// =====================================================

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PasswordChanged", policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireClaim(
            "must_change_password",
            "false");
    });
});

// =====================================================
// 6. INFRASTRUCTURE
// =====================================================

builder.Services.AddScoped<StoredProcedureExecutor>();


// =====================================================
// 7. MODULO CATALOGO
// =====================================================

builder.Services.AddScoped<ICatalogRepository, CatalogRepository>();
builder.Services.AddScoped<ICatalogService, CatalogService>();


// =====================================================
// 8. MODULO AUTENTICACION
// =====================================================

builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();


// =====================================================
// 9. INICIALIZADOR ADMINISTRADOR
// =====================================================

builder.Services.AddScoped<AdminSeeder>();


// =====================================================
// 10. CONSTRUIR APLICACION
// =====================================================

var app = builder.Build();


// =====================================================
// 11. CREACION AUTOMATICA DEL ADMINISTRADOR
// =====================================================

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();

    var adminSeeder = scope.ServiceProvider
        .GetRequiredService<AdminSeeder>();

    await adminSeeder.SeedAsync();
}


// =====================================================
// 12. SWAGGER
// =====================================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "FisioMarca API v1");

        options.RoutePrefix = "swagger";
        options.DocumentTitle = "FisioMarca API";
    });
}


// =====================================================
// 13. PIPELINE HTTP
// =====================================================

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

