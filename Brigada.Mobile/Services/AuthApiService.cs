using System.Net.Http.Json;
using Brigada.Application.DTOs.Auth;

namespace Brigada.Mobile.Services;

public class AuthApiService
{
    private readonly HttpClient _httpClient;

    public AuthApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/Auth/login",
            request
        );

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                "Usuario o contraseña incorrectos. Verifica tus datos."
            );
        }

        var resultado = await response.Content
            .ReadFromJsonAsync<LoginResponse>();

        if (resultado == null || string.IsNullOrWhiteSpace(resultado.Token))
        {
            throw new InvalidOperationException(
                "El servidor no devolvió un token válido."
            );
        }

        await SecureStorage.Default.SetAsync(
            "auth_token",
            resultado.Token
        );

        return resultado;
    }
}
