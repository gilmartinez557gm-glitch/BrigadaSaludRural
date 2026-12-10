using Brigada.Domain.Entities;
using Brigada.Domain.Enums;
using Brigada.Infrastructure.Persistence;
using Brigada.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;


namespace Brigada.Tests.Persistence;

public class ModeloFechasUtcTests
{

    private static BrigadaDbContext CrearContextoSqlServer()
    {
        var options = new DbContextOptionsBuilder<BrigadaDbContext>()
            .UseSqlServer(
                "Server=localhost\\SQLEXPRESS;Database=ModeloPrueba;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new BrigadaDbContext(options);
    }

    private static BrigadaDbContext CrearContextoInMemory()
    {
        var options = new DbContextOptionsBuilder<BrigadaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new BrigadaDbContext(options);
    }

    [Fact]
    public void DateTime_y_DateTime_anulable_usan_el_conversor_UTC_y_datetime2()
    {
        using var context = CrearContextoSqlServer();

        var fechas = context.Model.GetEntityTypes()
            .SelectMany(e => e.GetProperties())
            .Where(p =>
                (Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType)
                == typeof(DateTime))
            .ToList();

        Assert.Contains(fechas, p => p.ClrType == typeof(DateTime));
        Assert.Contains(fechas, p => p.ClrType == typeof(DateTime?));

        Assert.All(fechas, propiedad =>
        {
            Assert.IsType<UtcDateTimeConverter>(
                propiedad.GetValueConverter());

            Assert.Equal("datetime2", propiedad.GetColumnType());
        });
    }

    [Fact]
    public void DateOnly_no_tiene_conversor_y_conserva_tipo_date()
    {
        using var context = CrearContextoSqlServer();

        var fechas = context.Model.GetEntityTypes()
            .SelectMany(e => e.GetProperties())
            .Where(p =>
                (Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType)
                == typeof(DateOnly))
            .ToList();

        Assert.NotEmpty(fechas);

        Assert.All(fechas, propiedad =>
        {
            Assert.Null(propiedad.GetValueConverter());
            Assert.Equal("date", propiedad.GetColumnType());
        });
    }

    [Fact]
    public void SaveChanges_Sincrono_asigna_fechas_de_auditoria()
    {
        using var context = CrearContextoInMemory();

        var paciente = new Paciente
        {
            Id = Guid.NewGuid(),
            NombreCompleto = "Paciente Prueba Sincrona",
            FechaNacimiento = new DateOnly(1990, 1, 1),
            Sexo = Sexo.Femenino,
            ComunidadId = 1,
            FotoBase64 = "AAAA"
        };

        context.Pacientes.Add(paciente);

        var antesDeGuardar = DateTime.UtcNow;

        context.SaveChanges();

        var despuesDeGuardar = DateTime.UtcNow;

        Assert.InRange(
            paciente.FechaCreacion,
            antesDeGuardar,
            despuesDeGuardar);

        Assert.Equal(
            paciente.FechaCreacion.Ticks,
            paciente.FechaRegistro.Ticks);

        Assert.Equal(DateTimeKind.Utc, paciente.FechaCreacion.Kind);
        Assert.Equal(DateTimeKind.Utc, paciente.FechaRegistro.Kind);
        Assert.Null(paciente.FechaModificacion);
    }

}

