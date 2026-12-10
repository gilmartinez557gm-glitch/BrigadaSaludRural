using Brigada.Infrastructure.Persistence.Converters;

namespace Brigada.Tests.Persistence;

public class UtcDateTimeConverterTests
{
    private static readonly DateTime InstanteUtc =
        new DateTime(2026, 12, 7, 21, 49, 12, DateTimeKind.Utc)
            .AddTicks(1234567);

    private static DateTime Guardar(DateTime valor) =>
        (DateTime)new UtcDateTimeConverter()
            .ConvertToProvider(valor)!;

    private static DateTime Leer(DateTime valor) =>
        (DateTime)new UtcDateTimeConverter()
            .ConvertFromProvider(valor)!;

    [Fact]
    public void Guardar_Utc_conserva_instante_y_Kind()
    {
        var resultado = Guardar(InstanteUtc);

        Assert.Equal(DateTimeKind.Utc, resultado.Kind);
        Assert.Equal(InstanteUtc.Ticks, resultado.Ticks);
    }

    [Fact]
    public void Guardar_Unspecified_se_asume_UTC_sin_desplazar()
    {
        var entrada = DateTime.SpecifyKind(
            InstanteUtc, DateTimeKind.Unspecified);

        var resultado = Guardar(entrada);

        Assert.Equal(DateTimeKind.Utc, resultado.Kind);
        Assert.Equal(entrada.Ticks, resultado.Ticks);
    }

    [Fact]
    public void Guardar_Local_conserva_el_mismo_instante()
    {
        var local = InstanteUtc.ToLocalTime();

        Assert.Equal(DateTimeKind.Local, local.Kind);

        var resultado = Guardar(local);

        Assert.Equal(DateTimeKind.Utc, resultado.Kind);
        Assert.Equal(InstanteUtc.Ticks, resultado.Ticks);

        if (TimeZoneInfo.Local.GetUtcOffset(InstanteUtc) != TimeSpan.Zero)
        {
            Assert.NotEqual(local.Ticks, resultado.Ticks);
        }
    }

    [Theory]
    [InlineData(DateTimeKind.Unspecified)]
    [InlineData(DateTimeKind.Utc)]
    public void Leer_marca_UTC_sin_cambiar_ticks(DateTimeKind kind)
    {
        var entrada = DateTime.SpecifyKind(InstanteUtc, kind);

        var resultado = Leer(entrada);

        Assert.Equal(DateTimeKind.Utc, resultado.Kind);
        Assert.Equal(entrada.Ticks, resultado.Ticks);
    }
}

