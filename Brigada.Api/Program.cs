using Brigada.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Brigada.Application.Interfaces;
using Brigada.Infrastructure.Services;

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
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
builder.Services.AddScoped<DbInitializer>();
builder.Services.AddDbContext<BrigadaDbContext>(options =>
    options.UseSqlServer(connectionString)
);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
