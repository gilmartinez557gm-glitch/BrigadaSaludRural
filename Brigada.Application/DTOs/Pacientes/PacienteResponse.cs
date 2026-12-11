namespace Brigada.Application.DTOs.Pacientes;

public class PacienteResponse
{
    public Guid Id { get; set; }

    public string? Dni { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public DateOnly FechaNacimiento { get; set; }

    public string Sexo { get; set; } = string.Empty;

    public int ComunidadId { get; set; }

    public string ComunidadNombre { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public string? Alergias { get; set; }
}

