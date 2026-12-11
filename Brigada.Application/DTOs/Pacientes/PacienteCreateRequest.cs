using Brigada.Domain.Enums;

namespace Brigada.Application.DTOs.Pacientes;

public class PacienteCreateRequest
{
    public string? Dni { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public DateOnly FechaNacimiento { get; set; }

    public Sexo Sexo { get; set; }

    public int ComunidadId { get; set; }

    public string? Telefono { get; set; }

    public string? Alergias { get; set; }
}
