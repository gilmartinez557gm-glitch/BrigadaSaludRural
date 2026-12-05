using Brigada.Application.Validators;
using Brigada.Domain.Entities;
using Xunit;

namespace Brigada.Tests.Validators;

public class AtencionValidatorTests
{
    [Fact]
    public void Validate_CuandoTemperaturaSupera43_DebeDevolverError()
    {
        // Arrange
        var validator = new AtencionValidator();

        var atencion = new Atencion
        {
            PresionSistolica = 120,
            PresionDiastolica = 80,
            TemperaturaC = 45,
            PesoKg = 70
        };

        // Act
        var errores = validator.Validate(atencion);

        // Assert
        Assert.Contains(
            errores,
            error => error.Contains("temperatura"));
    }

    [Fact]
    public void Validate_CuandoPresionSistolicaEsMenor60_DebeDevolverError()
    {
        // Arrange
        var validator = new AtencionValidator();

        var atencion = new Atencion
        {
            PresionSistolica = 50,
            PresionDiastolica = 80,
            TemperaturaC = 36.5m,
            PesoKg = 70
        };

        // Act
        var errores = validator.Validate(atencion);

        // Assert
        Assert.Contains(
            errores,
            error => error.Contains("sistólica"));
    }

    [Fact]
    public void Validate_CuandoPresionDiastolicaEsMenor40_DebeDevolverError()
    {
        // Arrange
        var validator = new AtencionValidator();

        var atencion = new Atencion
        {
            PresionSistolica = 120,
            PresionDiastolica = 30,
            TemperaturaC = 36.5m,
            PesoKg = 70
        };

        // Act
        var errores = validator.Validate(atencion);

        // Assert
        Assert.Contains(
            errores,
            error => error.Contains("diastólica"));
    }

    [Fact]
    public void Validate_CuandoPesoEsMenor1_DebeDevolverError()
    {
        // Arrange
        var validator = new AtencionValidator();

        var atencion = new Atencion
        {
            PresionSistolica = 120,
            PresionDiastolica = 80,
            TemperaturaC = 36.5m,
            PesoKg = 0.5m
        };

        // Act
        var errores = validator.Validate(atencion);

        // Assert
        Assert.Contains(
            errores,
            error => error.Contains("peso"));
    }

    [Fact]
    public void Validate_CuandoPesoSupera300_DebeDevolverError()
    {
        // Arrange
        var validator = new AtencionValidator();

        var atencion = new Atencion
        {
            PresionSistolica = 120,
            PresionDiastolica = 80,
            TemperaturaC = 36.5m,
            PesoKg = 301
        };

        // Act
        var errores = validator.Validate(atencion);

        // Assert
        Assert.Contains(
            errores,
            error => error.Contains("peso"));
    }

    [Fact]
    public void Validate_CuandoTodosLosDatosSonValidos_DebeDevolverListaVacia()
    {
        // Arrange
        var validator = new AtencionValidator();

        var atencion = new Atencion
        {
            PresionSistolica = 120,
            PresionDiastolica = 80,
            TemperaturaC = 36.5m,
            PesoKg = 70
        };

        // Act
        var errores = validator.Validate(atencion);

        // Assert
        Assert.Empty(errores);
    }




}

