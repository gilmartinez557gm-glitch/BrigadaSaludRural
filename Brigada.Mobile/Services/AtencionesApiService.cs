using System.Net.Http.Headers;
using System.Net.Http.Json;
using Brigada.Application.DTOs.Atenciones;

namespace Brigada.Mobile.Services;

public sealed class AtencionesApiService
{
    private readonly HttpClient _httpClient;
    private readonly LocalAtencionQueue _queue;
    public AtencionesApiService(HttpClient httpClient, LocalAtencionQueue queue)
    {
        _httpClient = httpClient;
        _queue = queue;
    }

    private async Task AgregarTokenAsync()
    {
        var token = await SecureStorage.Default.GetAsync("auth_token");
        if (string.IsNullOrWhiteSpace(token))
            throw new UnauthorizedAccessException("La sesión ha expirado. Inicia sesión nuevamente.");
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<List<AtencionResponse>> ObtenerAsync(Guid pacienteId)
    {
        await AgregarTokenAsync();
        return await _httpClient.GetFromJsonAsync<List<AtencionResponse>>($"api/Atenciones?pacienteId={pacienteId}") ?? new();
    }

    public async Task<AtencionResponse> CrearAsync(AtencionCreateRequest request)
    {
        if (request.Id == Guid.Empty) request.Id = Guid.NewGuid();
        try { return await CrearEnServidorAsync(request); }
        catch (HttpRequestException ex) when (ex.StatusCode is null)
        {
            await _queue.AgregarAsync(request);
            throw new AtencionGuardadaLocalmenteException("No hay conexión. La atención se guardó cifrada en el dispositivo y queda pendiente de sincronizar.", ex);
        }
    }

    public async Task<AtencionResponse> CrearEnServidorAsync(AtencionCreateRequest request)
    {
        await AgregarTokenAsync();
        var response = await _httpClient.PostAsJsonAsync("api/Atenciones", request);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"No se pudo guardar la atención: {await response.Content.ReadAsStringAsync()}");
        return await response.Content.ReadFromJsonAsync<AtencionResponse>()
            ?? throw new InvalidOperationException("El servidor no devolvió la atención guardada.");
    }
}

public sealed class AtencionGuardadaLocalmenteException(string message, Exception innerException)
    : Exception(message, innerException);
