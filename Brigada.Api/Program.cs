using Brigada.Infrastructure.Services.Pacientes;
using Brigada.Infrastructure.Services.Atenciones;
using Brigada.Application.Interfaces;
using Brigada.Infrastructure.Persistence;
using Brigada.Infrastructure.Services;
using Brigada.Infrastructure.Services.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Railway indica el puerto en la variable PORT.
var puerto = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(puerto))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{puerto}");
}

// PostgreSQL: DATABASE_URL (Railway) o ConnectionStrings:DefaultConnection (local).
var connectionString = CadenaConexionPostgres.Resolver(
    builder.Configuration["DATABASE_URL"],
    builder.Configuration.GetConnectionString("DefaultConnection"));

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No se encontró DATABASE_URL ni DefaultConnection.");
}

// Add services to the container.

builder.Services.AddControllers();

// Límite de intentos de inicio de sesión por dirección IP
// (política de seguridad, sección 17).
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = async (context, cancellationToken) =>
    {
        await context.HttpContext.Response.WriteAsJsonAsync(
            new
            {
                mensaje = "Demasiados intentos de inicio de sesión. "
                    + "Intente nuevamente dentro de un minuto."
            },
            cancellationToken);
    };

    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetSlidingWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 6,
                QueueLimit = 0
            }));
});
builder.Services.AddAuthorization();

var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtSecret = jwtSettings["SecretKey"];

if (string.IsNullOrWhiteSpace(jwtSecret))
{
    throw new InvalidOperationException(
        "No se encontró la clave JWT.");
}

if (string.IsNullOrWhiteSpace(jwtSettings["Issuer"]) ||
    string.IsNullOrWhiteSpace(jwtSettings["Audience"]) ||
    Encoding.UTF8.GetByteCount(jwtSecret) < 32)
{
    throw new InvalidOperationException(
        "La configuración JWT está incompleta o no es segura.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],

            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSecret)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),

            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name
        };
    });
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPacienteService, PacienteService>();
builder.Services.AddScoped<IAtencionService, AtencionService>();
builder.Services.AddScoped<DbInitializer>();
builder.Services.AddDbContext<BrigadaDbContext>(options =>
    options.UseNpgsql(connectionString)
);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Railway termina HTTPS en su proxy; se respetan sus encabezados.
// ForwardLimit = 1 (valor por defecto) toma solo la IP que agrega el
// proxy de Railway, así un cliente no puede falsear su IP para saltarse
// el límite de intentos.
var encabezadosProxy = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor |
                       ForwardedHeaders.XForwardedProto
};
encabezadosProxy.KnownIPNetworks.Clear();
encabezadosProxy.KnownProxies.Clear();
app.UseForwardedHeaders(encabezadosProxy);

// Aplica las migraciones al iniciar solo si se activa por configuración
// (BaseDeDatos__AplicarMigracionesAlIniciar=true en Railway).
if (app.Configuration.GetValue<bool>("BaseDeDatos:AplicarMigracionesAlIniciar"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<BrigadaDbContext>();
    await db.Database.MigrateAsync();
}
// Inicialización de usuarios.
// Se habilitará únicamente cuando sea necesario.

// using (var scope = app.Services.CreateScope())
// {
//     var initializer = scope.ServiceProvider
//         .GetRequiredService<DbInitializer>();
//
//     await initializer.InitializeAsync();
// }

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();

