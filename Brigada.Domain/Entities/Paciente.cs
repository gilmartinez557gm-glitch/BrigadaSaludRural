using Brigada.Domain.Enums;

namespace Brigada.Domain.Entities;

public class Paciente
{
    public Guid Id { get; set; }

    public string? Dni { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public DateOnly FechaNacimiento { get; set; }

    public Sexo Sexo { get; set; }

    public int ComunidadId { get; set; }

    public string? Telefono { get; set; }

    public string? Alergias { get; set; }

    public string FotoBase64 { get; set; } = string.Empty;

    public double? Latitud { get; set; }

    public double? Longitud { get; set; }

    public DateTime FechaRegistro { get; set; }
    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public Comunidad? Comunidad { get; set; }

    public ICollection<Atencion> Atenciones { get; set; } = new List<Atencion>();
}
