namespace Brigada.Application.DTOs.Atenciones;

public sealed class AtencionCreateRequest
{
    // The client assigns this once so a retry after a lost response cannot duplicate a visit.
    public Guid Id { get; set; }
    public Guid PacienteId { get; set; }
    public DateTime FechaAtencion { get; set; }
    public int PresionSistolica { get; set; }
    public int PresionDiastolica { get; set; }
    public decimal TemperaturaC { get; set; }
    public decimal PesoKg { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string Diagnostico { get; set; } = string.Empty;
    public string Tratamiento { get; set; } = string.Empty;
    public DateOnly? ProximoControl { get; set; }
}
