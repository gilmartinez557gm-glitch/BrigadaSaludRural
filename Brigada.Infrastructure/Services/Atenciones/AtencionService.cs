using Brigada.Application.DTOs.Atenciones;
using Brigada.Application.Interfaces;
using Brigada.Application.Validators;
using Brigada.Domain.Entities;
using Brigada.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Brigada.Infrastructure.Services.Atenciones;

public sealed class AtencionService : IAtencionService
{
    private readonly BrigadaDbContext _context;

    public AtencionService(BrigadaDbContext context) => _context = context;

    public async Task<List<AtencionResponse>> ObtenerAsync(Guid? pacienteId)
    {
        var query = _context.Atenciones.AsNoTracking().Include(a => a.Paciente).AsQueryable();
        if (pacienteId.HasValue)
            query = query.Where(a => a.PacienteId == pacienteId.Value);

        var registros = await query.OrderByDescending(a => a.FechaAtencion).ToListAsync();
        return registros.Select(Mapear).ToList();
    }

    public async Task<AtencionResponse?> CrearAsync(AtencionCreateRequest request, int usuarioId)
    {
        if (request.Id != Guid.Empty)
        {
            var repetida = await _context.Atenciones.AsNoTracking()
                .Include(a => a.Paciente)
                .FirstOrDefaultAsync(a => a.Id == request.Id);
            if (repetida is not null)
            {
                if (repetida.AtendidoPorId != usuarioId)
                    throw new InvalidOperationException("El identificador de atención ya está en uso.");
                return Mapear(repetida);
            }
        }

        if (request.PacienteId == Guid.Empty ||
            string.IsNullOrWhiteSpace(request.Motivo) ||
            string.IsNullOrWhiteSpace(request.Diagnostico) ||
            string.IsNullOrWhiteSpace(request.Tratamiento))
            throw new InvalidOperationException("Paciente, motivo, diagnóstico y tratamiento son obligatorios.");

        if (!await _context.Pacientes.AnyAsync(p => p.Id == request.PacienteId))
            return null;
        if (!await _context.Usuarios.AnyAsync(u => u.Id == usuarioId))
            throw new InvalidOperationException("El usuario autenticado ya no existe.");

        var atencion = new Atencion
        {
            Id = request.Id == Guid.Empty ? Guid.NewGuid() : request.Id,
            PacienteId = request.PacienteId,
            FechaAtencion = request.FechaAtencion == default ? DateTime.UtcNow : request.FechaAtencion,
            PresionSistolica = request.PresionSistolica,
            PresionDiastolica = request.PresionDiastolica,
            TemperaturaC = request.TemperaturaC,
            PesoKg = request.PesoKg,
            Motivo = request.Motivo.Trim(),
            Diagnostico = request.Diagnostico.Trim(),
            Tratamiento = request.Tratamiento.Trim(),
            ProximoControl = request.ProximoControl,
            AtendidoPorId = usuarioId
        };

        var errores = new AtencionValidator().Validate(atencion);
        if (errores.Count > 0)
            throw new InvalidOperationException(string.Join(" ", errores));

        _context.Atenciones.Add(atencion);
        await _context.SaveChangesAsync();
        await _context.Entry(atencion).Reference(a => a.Paciente).LoadAsync();
        return Mapear(atencion);
    }

    private static AtencionResponse Mapear(Atencion a) => new()
    {
        Id = a.Id,
        PacienteId = a.PacienteId,
        PacienteNombre = a.Paciente?.NombreCompleto ?? string.Empty,
        FechaAtencion = a.FechaAtencion,
        PresionSistolica = a.PresionSistolica,
        PresionDiastolica = a.PresionDiastolica,
        TemperaturaC = a.TemperaturaC,
        PesoKg = a.PesoKg,
        Motivo = a.Motivo,
        Diagnostico = a.Diagnostico,
        Tratamiento = a.Tratamiento,
        ProximoControl = a.ProximoControl,
        TieneAlerta = a.TieneAlerta,
        AtendidoPorId = a.AtendidoPorId
    };
}

