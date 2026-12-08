using Brigada.Application.Interfaces;
using Brigada.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Brigada.Infrastructure.Services;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<Usuario> _passwordHasher = new();

    public string HashPassword(string password)
    {
        var usuario = new Usuario();

        return _passwordHasher.HashPassword(usuario, password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        var usuario = new Usuario();

        var resultado = _passwordHasher.VerifyHashedPassword(
            usuario,
            passwordHash,
            password
        );

        return resultado != PasswordVerificationResult.Failed;
    }
}
