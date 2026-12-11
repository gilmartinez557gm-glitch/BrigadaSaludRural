using Brigada.Application.DTOs.Auth;

namespace Brigada.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
}