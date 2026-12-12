using Brigada.Application.DTOs.Atenciones;

namespace Brigada.Application.Interfaces;

public interface IAtencionService
{
    Task<List<AtencionResponse>> ObtenerAsync(Guid? pacienteId);
    Task<AtencionResponse?> CrearAsync(AtencionCreateRequest request, int usuarioId);
}
