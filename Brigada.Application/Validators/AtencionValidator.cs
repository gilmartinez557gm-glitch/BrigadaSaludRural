using Brigada.Domain.Entities;

namespace Brigada.Application.Validators;

public class AtencionValidator
{
    public List<string> Validate(Atencion atencion)
    {
        var errores = new List<string>();

        if (atencion.PresionSistolica < 60 ||
            atencion.PresionSistolica > 250)
        {
            errores.Add("La presión sistólica debe estar entre 60 y 250.");
        }

        if (atencion.PresionDiastolica < 40 ||
            atencion.PresionDiastolica > 150)
        {
            errores.Add("La presión diastólica debe estar entre 40 y 150.");
        }

        if (atencion.TemperaturaC < 34 ||
            atencion.TemperaturaC > 43)
        {
            errores.Add("La temperatura debe estar entre 34 y 43 °C.");
        }

        if (atencion.PesoKg < 1 ||
            atencion.PesoKg > 300)
        {
            errores.Add("El peso debe estar entre 1 y 300 kg.");
        }

        return errores;
    }
}

