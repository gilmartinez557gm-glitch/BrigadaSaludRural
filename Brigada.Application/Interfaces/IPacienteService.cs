using Brigada.Application.DTOs.Pacientes;

namespace Brigada.Application.Interfaces;

public interface IPacienteService
{
    Task<List<PacienteResponse>> ObtenerTodosAsync();

    Task<PacienteResponse?> ObtenerPorIdAsync(Guid id);

    Task<PacienteResponse> CrearAsync(PacienteCreateRequest request);

    Task<List<ComunidadResponse>> ObtenerComunidadesAsync();
}
