using Brigada.Application.DTOs.Auth;
using Brigada.Application.Interfaces;
using Brigada.Domain.Entities;
using Brigada.Domain.Enums;
using Brigada.Infrastructure.Persistence;
using Brigada.Infrastructure.Services.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Brigada.Tests.Auth;

public class AuthServiceTests
{
    private static (BrigadaDbContext Context, AuthService Service)
        CrearServicio()
    {
        var options = new DbContextOptionsBuilder<BrigadaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new BrigadaDbContext(options);

        var hasher = new FakePasswordHasher();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:SecretKey"] = "ClaveDePruebaSeguraDeAlMenos32Bytes123456",
                ["Jwt:Issuer"] = "BrigadaSaludRural",
                ["Jwt:Audience"] = "BrigadaSaludRural.Mobile"
            })
            .Build();

        var service = new AuthService(context, hasher, configuration);

        return (context, service);
    }

    private static Usuario CrearUsuario()
    {
        return new Usuario
        {
            Id = 1,
            NombreCompleto = "Médico de Prueba",
            NombreUsuario = "medico1",
            PasswordHash = "hash-correcto",
            Rol = RolUsuario.Medico
        };
    }

    [Fact]
    public async Task LoginAsync_CredencialesCorrectas_DevuelveToken()
    {
        var (context, service) = CrearServicio();
        using (context)
        {
            context.Usuarios.Add(CrearUsuario());
            await context.SaveChangesAsync();

            var resultado = await service.LoginAsync(new LoginRequest
            {
                NombreUsuario = "medico1",
                Password = "123456"
            });

            Assert.NotNull(resultado);
            Assert.False(string.IsNullOrWhiteSpace(resultado.Token));
            Assert.Equal(1, resultado.UsuarioId);
            Assert.Equal("medico1", resultado.NombreUsuario);
            Assert.Equal("Medico", resultado.Rol);
            Assert.True(resultado.Expira > DateTime.UtcNow);
        }
    }

    [Fact]
    public async Task LoginAsync_ContrasenaIncorrecta_DevuelveNull()
    {
        var (context, service) = CrearServicio();
        using (context)
        {
            context.Usuarios.Add(CrearUsuario());
            await context.SaveChangesAsync();

            var resultado = await service.LoginAsync(new LoginRequest
            {
                NombreUsuario = "medico1",
                Password = "incorrecta"
            });

            Assert.Null(resultado);
        }
    }

    [Fact]
    public async Task LoginAsync_UsuarioInexistente_DevuelveNull()
    {
        var (context, service) = CrearServicio();
        using (context)
        {
            var resultado = await service.LoginAsync(new LoginRequest
            {
                NombreUsuario = "desconocido",
                Password = "123456"
            });

            Assert.Null(resultado);
        }
    }

    [Theory]
    [InlineData("", "123456")]
    [InlineData("medico1", "")]
    [InlineData(" ", " ")]
    public async Task LoginAsync_CredencialesVacias_DevuelveNull(
        string usuario,
        string password)
    {
        var (context, service) = CrearServicio();
        using (context)
        {
            var resultado = await service.LoginAsync(new LoginRequest
            {
                NombreUsuario = usuario,
                Password = password
            });

            Assert.Null(resultado);
        }
    }

    private sealed class FakePasswordHasher : IPasswordHasherService
    {
        public string HashPassword(string password) => "hash-correcto";

        public bool VerifyPassword(string password, string passwordHash)
        {
            return password == "123456" &&
                   passwordHash == "hash-correcto";
        }
    }
}
