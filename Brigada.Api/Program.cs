using Brigada.Infrastructure.Services.Pacientes;
using Brigada.Infrastructure.Services.Atenciones;
using Brigada.Application.Interfaces;
using Brigada.Infrastructure.Persistence;
using Brigada.Infrastructure.Services;
using Brigada.Infrastructure.Services.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No se encontró DefaultConnection.");
}

// Add services to the container.

builder.Services.AddControllers();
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
    options.UseSqlServer(connectionString)
);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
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

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();

