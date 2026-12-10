using Brigada.Infrastructure.Persistence;
using Brigada.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace Brigada.Tests.Persistence;

public class ModeloFechasUtcTests
{
    private static BrigadaDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<BrigadaDbContext>()
            .UseSqlServer(
                "Server=.;Database=ModeloPrueba;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new BrigadaDbContext(options);
    }

    [Fact]
    public void DateTime_y_DateTime_anulable_usan_el_conversor_UTC_y_datetime2()
    {
        using var context = CrearContexto();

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
        using var context = CrearContexto();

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
}

