namespace Brigada.Domain.Entities;

public class Atencion
{
    public Guid Id { get; set; }

    public Guid PacienteId { get; set; }

    public DateTime FechaAtencion { get; set; }
    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public int PresionSistolica { get; set; }

    public int PresionDiastolica { get; set; }

    public decimal TemperaturaC { get; set; }

    public decimal PesoKg { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public string Diagnostico { get; set; } = string.Empty;

    public string Tratamiento { get; set; } = string.Empty;

    public DateOnly? ProximoControl { get; set; }

    public bool TieneAlerta => TemperaturaC >= 38.0m ||
        (PresionSistolica >= 140 || PresionDiastolica >= 90);

    public int AtendidoPorId { get; set; }

    public Paciente? Paciente { get; set; }

    public Usuario? AtendidoPor { get; set; }
}
