namespace Brigada.Application.DTOs.Atenciones;

public sealed class AtencionResponse
{
    public Guid Id { get; set; }
    public Guid PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public DateTime FechaAtencion { get; set; }
    public int PresionSistolica { get; set; }
    public int PresionDiastolica { get; set; }
    public decimal TemperaturaC { get; set; }
    public decimal PesoKg { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string Diagnostico { get; set; } = string.Empty;
    public string Tratamiento { get; set; } = string.Empty;
    public DateOnly? ProximoControl { get; set; }
    public bool TieneAlerta { get; set; }
    public int AtendidoPorId { get; set; }
}
