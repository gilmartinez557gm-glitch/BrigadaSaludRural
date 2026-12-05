namespace Brigada.Domain.Entities;

public class Comunidad
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public ICollection<Paciente> Pacientes { get; set; } = new List<Paciente>();
}

