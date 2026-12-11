using Brigada.Application.DTOs.Pacientes;
using Brigada.Application.Interfaces;
using Brigada.Domain.Entities;
using Brigada.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Brigada.Application.Validators;

namespace Brigada.Infrastructure.Services.Pacientes;

public class PacienteService : IPacienteService
{
    private readonly BrigadaDbContext _context;

    public PacienteService(BrigadaDbContext context)
    {
        _context = context;
    }

    public async Task<List<PacienteResponse>> ObtenerTodosAsync()
    {
        return await _context.Pacientes
            .AsNoTracking()
            .Include(p => p.Comunidad)
            .OrderBy(p => p.NombreCompleto)
            .Select(p => MapearPaciente(p))
            .ToListAsync();
    }

    public async Task<PacienteResponse?> ObtenerPorIdAsync(Guid id)
    {
        var paciente = await _context.Pacientes
            .AsNoTracking()
            .Include(p => p.Comunidad)
            .FirstOrDefaultAsync(p => p.Id == id);

        return paciente == null ? null : MapearPaciente(paciente);
    }

    public async Task<PacienteResponse> CrearAsync(
    PacienteCreateRequest request)
    {
        var errores = new PacienteValidator().Validate(request);

        if (errores.Count > 0)
        {
            throw new InvalidOperationException(
                string.Join(" ", errores));
        }

        var dni = string.IsNullOrWhiteSpace(request.Dni)
            ? null
            : request.Dni.Trim();

        if (dni != null &&
            await _context.Pacientes.AnyAsync(p => p.Dni == dni))
        {
            throw new InvalidOperationException(
                "Ya existe un paciente registrado con ese DNI.");
        }

        var comunidad = await _context.Comunidades
            .FirstOrDefaultAsync(c => c.Id == request.ComunidadId);

        if (comunidad == null)
        {
            throw new InvalidOperationException(
                "La comunidad seleccionada no existe.");
        }

        var paciente = new Paciente
        {
            Id = Guid.NewGuid(),
            Dni = dni,
            NombreCompleto = request.NombreCompleto.Trim(),
            FechaNacimiento = request.FechaNacimiento,
            Sexo = request.Sexo,
            ComunidadId = request.ComunidadId,
            Telefono = request.Telefono?.Trim(),
            Alergias = request.Alergias?.Trim(),
            FotoBase64 = string.Empty
        };

        _context.Pacientes.Add(paciente);

        await _context.SaveChangesAsync();

        paciente.Comunidad = comunidad;

        return MapearPaciente(paciente);
    }

    public async Task<List<ComunidadResponse>> ObtenerComunidadesAsync()
    {
        return await _context.Comunidades
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .Select(c => new ComunidadResponse
            {
                Id = c.Id,
                Nombre = c.Nombre
            })
            .ToListAsync();
    }

    private static PacienteResponse MapearPaciente(Paciente paciente)
    {
        return new PacienteResponse
        {
            Id = paciente.Id,
            Dni = paciente.Dni,
            NombreCompleto = paciente.NombreCompleto,
            FechaNacimiento = paciente.FechaNacimiento,
            Sexo = paciente.Sexo.ToString(),
            ComunidadId = paciente.ComunidadId,
            ComunidadNombre = paciente.Comunidad?.Nombre ?? string.Empty,
            Telefono = paciente.Telefono,
            Alergias = paciente.Alergias
        };
    }
}
