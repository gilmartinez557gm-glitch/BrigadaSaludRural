using Brigada.Domain.Enums;

namespace Brigada.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public string NombreUsuario { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public RolUsuario Rol { get; set; }

    public ICollection<Atencion> Atenciones { get; set; } = new List<Atencion>();
}
