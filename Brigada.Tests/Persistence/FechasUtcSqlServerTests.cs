using Brigada.Domain.Entities;
using Brigada.Domain.Enums;
using Brigada.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace Brigada.Tests.Persistence;

public sealed class SqlServerFactAttribute : FactAttribute
{
    public const string Variable = "BRIGADA_TEST_CONNECTION";

    public SqlServerFactAttribute()
    {
        var cadena = Environment.GetEnvironmentVariable(Variable);

        if (string.IsNullOrWhiteSpace(cadena))
        {
            Skip = $"Defina {Variable} con una base exclusiva de pruebas.";
            return;
        }

        try
        {
            var conexion = new SqlConnectionStringBuilder(cadena);

            if (!string.Equals(
                conexion.InitialCatalog,
                "BrigadaSaludRural_Pruebas",
                StringComparison.OrdinalIgnoreCase))
            {
                Skip = "La base debe ser exactamente BrigadaSaludRural_Pruebas.";
            }
        }
        catch (ArgumentException)
        {
            Skip = "La cadena de conexión no tiene un formato válido.";
        }
    }
}

public class FechasUtcSqlServerTests
{
    private static BrigadaDbContext CrearContexto() =>
        new(new DbContextOptionsBuilder<BrigadaDbContext>()
            .UseSqlServer(
                Environment.GetEnvironmentVariable(
                    SqlServerFactAttribute.Variable))
            .Options);

    [SqlServerFact]
    public async Task Guardar_y_leer_conserva_el_mismo_instante_UTC()
    {
        var instante = new DateTime(
            2026, 12, 7, 21, 49, 12, DateTimeKind.Utc)
            .AddTicks(1234567);

        var pacienteId = Guid.NewGuid();
        var atencionId = Guid.NewGuid();

        await using (var context = CrearContexto())
        {
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            var medico = new Usuario
            {
                NombreCompleto = "Medico Prueba",
                NombreUsuario = "medico.prueba",
                PasswordHash = "x",
                Rol = RolUsuario.Medico
            };

            context.Usuarios.Add(medico);

            context.Pacientes.Add(new Paciente
            {
                Id = pacienteId,
                NombreCompleto = "Paciente Prueba",
                FechaNacimiento = new DateOnly(1990, 1, 1),
                Sexo = Sexo.Femenino,
                ComunidadId = 1,
                FotoBase64 = "AAAA"
            });

            await context.SaveChangesAsync();

            context.Atenciones.Add(new Atencion
            {
                Id = atencionId,
                PacienteId = pacienteId,
                AtendidoPorId = medico.Id,
                FechaAtencion = instante.ToLocalTime(),
                PresionSistolica = 120,
                PresionDiastolica = 80,
                TemperaturaC = 36.5m,
                PesoKg = 70m,
                Motivo = "m",
                Diagnostico = "d",
                Tratamiento = "t"
            });

            await context.SaveChangesAsync();
        }

        DateTime fechaCreacion;
        DateTime fechaRegistro;

        await using (var context = CrearContexto())
        {
            var atencion = await context.Atenciones
                .AsNoTracking()
                .SingleAsync(a => a.Id == atencionId);

            var paciente = await context.Pacientes
                .AsNoTracking()
                .SingleAsync(p => p.Id == pacienteId);

            Assert.Equal(DateTimeKind.Utc, atencion.FechaAtencion.Kind);
            Assert.Equal(instante.Ticks, atencion.FechaAtencion.Ticks);

            Assert.Equal(DateTimeKind.Utc, paciente.FechaCreacion.Kind);
            Assert.Equal(DateTimeKind.Utc, paciente.FechaRegistro.Kind);

            Assert.Null(paciente.FechaModificacion);

            fechaCreacion = paciente.FechaCreacion;
            fechaRegistro = paciente.FechaRegistro;

        }

        await using (var context = CrearContexto())
        {
            var pacienteDesconectado = new Paciente
            {
                Id = pacienteId,
                NombreCompleto = "Paciente Prueba",
                FechaNacimiento = new DateOnly(1990, 1, 1),
                Sexo = Sexo.Femenino,
                ComunidadId = 1,
                FotoBase64 = "AAAA",
                Telefono = "9999-9999",

                // Fechas manipuladas intencionalmente para la prueba.
                FechaCreacion = new DateTime(
                    2000, 1, 1, 0, 0, 0, DateTimeKind.Utc),

                FechaRegistro = new DateTime(
                    2001, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            };

            context.Pacientes.Update(pacienteDesconectado);

            await context.SaveChangesAsync();
        }

        await using (var context = CrearContexto())
        {
            var paciente = await context.Pacientes
                .AsNoTracking()
                .SingleAsync(p => p.Id == pacienteId);
            Assert.NotEqual(
                new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks,
                fechaCreacion.Ticks);

            Assert.NotEqual(
                new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks,
                fechaRegistro.Ticks);

            Assert.NotNull(paciente.FechaModificacion);

            Assert.Equal(
                DateTimeKind.Utc,
                paciente.FechaModificacion!.Value.Kind);

            Assert.Equal(
                fechaCreacion.Ticks,
                paciente.FechaCreacion.Ticks);

            Assert.Equal(
                fechaRegistro.Ticks,
                paciente.FechaRegistro.Ticks);

            Assert.True(
                paciente.FechaModificacion >= paciente.FechaCreacion);
        }
    }
}

