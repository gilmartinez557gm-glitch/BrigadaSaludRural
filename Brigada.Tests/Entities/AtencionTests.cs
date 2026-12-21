using Brigada.Domain.Entities;
using Xunit;

namespace Brigada.Tests.Entities;

public class AtencionTests
{
    [Fact]
    public void TieneAlerta_CuandoTemperaturaEs38_DebeSerTrue()
    {
        // Arrange: preparamos una atención médica.
        var atencion = new Atencion
        {
            TemperaturaC = 38.0m,
            PresionSistolica = 120,
            PresionDiastolica = 80
        };

        // Act: consultamos si tiene alerta.
        var resultado = atencion.TieneAlerta;

        // Assert: verificamos el resultado.
        Assert.True(resultado);
    }

    [Fact]
    public void TieneAlerta_CuandoTemperaturaEsNormalYPresionEsNormal_DebeSerFalse()
    {
        // Arrange
        var atencion = new Atencion
        {
            TemperaturaC = 36.5m,
            PresionSistolica = 120,
            PresionDiastolica = 80
        };

        // Act
        var resultado = atencion.TieneAlerta;

        // Assert
        Assert.False(resultado);
    }

    [Fact]
    public void TieneAlerta_CuandoPresionEs140Sobre90_DebeSerTrue()
    {
        // Arrange
        var atencion = new Atencion
        {
            TemperaturaC = 36.5m,
            PresionSistolica = 140,
            PresionDiastolica = 90
        };

        // Act
        var resultado = atencion.TieneAlerta;

        // Assert
        Assert.True(resultado);
    }

    [Fact]
    public void TieneAlerta_CuandoPresionEs160Sobre85_DebeSerTrue()
    {
        // Arrange
        var atencion = new Atencion
        {
            TemperaturaC = 36.5m,
            PresionSistolica = 160,
            PresionDiastolica = 85
        };

        // Act
        var resultado = atencion.TieneAlerta;

        // Assert
        Assert.True(atencion.TieneAlerta);
    }

    [Fact]
    public void TieneAlerta_CuandoPresionEs135Sobre100_DebeSerTrue()
    {
        // Arrange
        var atencion = new Atencion
        {
            TemperaturaC = 36.5m,
            PresionSistolica = 135,
            PresionDiastolica = 100
        };

        // Act
        var resultado = atencion.TieneAlerta;

        // Assert
        Assert.True(atencion.TieneAlerta);
    }





    // Protocolo SESAL PT33:2018: alerta si sistólica >= 140 O diastólica >= 90.
    [Theory]
    [InlineData(140, 89, true)]
    [InlineData(139, 90, true)]
    [InlineData(139, 89, false)]
    [InlineData(120, 80, false)]
    public void TieneAlerta_UsaUmbral140O90(
        int sistolica, int diastolica, bool esperado)
    {
        var atencion = new Atencion
        {
            TemperaturaC = 36.5m,
            PresionSistolica = sistolica,
            PresionDiastolica = diastolica
        };

        Assert.Equal(esperado, atencion.TieneAlerta);
    }
}
