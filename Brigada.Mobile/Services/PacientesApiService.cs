using System.Net.Http.Headers;
using System.Net.Http.Json;
using Brigada.Application.DTOs.Pacientes;

namespace Brigada.Mobile.Services;

public class PacientesApiService
{
    private readonly HttpClient _httpClient;

    public PacientesApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    private async Task AgregarTokenAsync()
    {
        var token = await SecureStorage.Default.GetAsync("auth_token");

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new UnauthorizedAccessException(
                "La sesión ha expirado. Inicia sesión nuevamente.");
        }

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<List<PacienteResponse>> ObtenerTodosAsync()
    {
        await AgregarTokenAsync();

        return await _httpClient.GetFromJsonAsync<List<PacienteResponse>>(
            "api/Pacientes") ?? new List<PacienteResponse>();
    }

    public async Task<List<ComunidadResponse>> ObtenerComunidadesAsync()
    {
        await AgregarTokenAsync();

        return await _httpClient.GetFromJsonAsync<List<ComunidadResponse>>(
            "api/Pacientes/comunidades") ?? new List<ComunidadResponse>();
    }

    public async Task<PacienteResponse> CrearAsync(
        PacienteCreateRequest request)
    {
        await AgregarTokenAsync();

        var response = await _httpClient.PostAsJsonAsync(
            "api/Pacientes",
            request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"No se pudo registrar el paciente: {error}");
        }

        var paciente = await response.Content
            .ReadFromJsonAsync<PacienteResponse>();

        return paciente ?? throw new InvalidOperationException(
            "El servidor no devolvió los datos del paciente.");
    }
}
