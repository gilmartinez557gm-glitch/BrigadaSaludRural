using Brigada.Application.DTOs.Pacientes;
using System;

namespace Brigada.Application.Validators;

public class PacienteValidator
{
    public List<string> Validate(PacienteCreateRequest paciente)
    {
        var errores = new List<string>();

        if (string.IsNullOrWhiteSpace(paciente.NombreCompleto))
        {
            errores.Add("El nombre completo es obligatorio.");
        }
        else if (paciente.NombreCompleto.Trim().Length > 120)
        {
            errores.Add("El nombre no puede superar 120 caracteres.");
        }

        if (paciente.Dni?.Trim().Length > 15)
        {
            errores.Add("El DNI no puede superar 15 caracteres.");
        }

        if (paciente.FechaNacimiento == default ||
            paciente.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
        {
            errores.Add("La fecha de nacimiento no es válida.");
        }

        if (!Enum.IsDefined(paciente.Sexo))
        {
            errores.Add("Debe seleccionar un sexo válido.");
        }

        if (paciente.ComunidadId <= 0)
        {
            errores.Add("Debe seleccionar una comunidad.");
        }

        if (paciente.Telefono?.Trim().Length > 9)
        {
            errores.Add("El teléfono no puede superar 9 caracteres.");
        }

        if (paciente.Alergias?.Trim().Length > 300)
        {
            errores.Add("Las alergias no pueden superar 300 caracteres.");
        }

        return errores;
    }
}
