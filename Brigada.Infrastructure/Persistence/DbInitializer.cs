using Brigada.Application.Interfaces;
using Brigada.Domain.Entities;
using Brigada.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Brigada.Infrastructure.Persistence;

public class DbInitializer
{
    private readonly BrigadaDbContext _context;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IConfiguration _configuration;

    public DbInitializer(
        BrigadaDbContext context,
        IPasswordHasherService passwordHasher,
        IConfiguration configuration)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task InitializeAsync()
    {
        string passwordCoordinador = ObtenerPassword("Coordinador");
        string passwordMedico1 = ObtenerPassword("Medico1");
        string passwordMedico2 = ObtenerPassword("Medico2");

        await CrearUsuarioSiNoExisteAsync(
            "Coordinador General",
            "coordinador",
            passwordCoordinador,
            RolUsuario.Coordinador);

        await CrearUsuarioSiNoExisteAsync(
            "Médico 1",
            "medico1",
            passwordMedico1,
            RolUsuario.Medico);

        await CrearUsuarioSiNoExisteAsync(
            "Médico 2",
            "medico2",
            passwordMedico2,
            RolUsuario.Medico);

        await _context.SaveChangesAsync();
    }

    private string ObtenerPassword(string nombre)
    {
        string? password =
            _configuration[$"UsuariosIniciales:{nombre}"];

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                $"No se encontró la contraseña de UsuariosIniciales:{nombre}.");
        }

        return password;
    }

    private async Task CrearUsuarioSiNoExisteAsync(
        string nombreCompleto,
        string nombreUsuario,
        string password,
        RolUsuario rol)
    {
        bool existe = await _context.Usuarios
            .AnyAsync(u => u.NombreUsuario == nombreUsuario);

        if (existe)
            return;

        var usuario = new Usuario
        {
            NombreCompleto = nombreCompleto,
            NombreUsuario = nombreUsuario,
            PasswordHash = _passwordHasher.HashPassword(password),
            Rol = rol
        };

        _context.Usuarios.Add(usuario);
    }
}
