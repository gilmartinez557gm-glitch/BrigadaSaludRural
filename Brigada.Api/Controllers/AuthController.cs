using Brigada.Application.DTOs.Auth;
using Brigada.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Brigada.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request)
    {
        var resultado = await _authService.LoginAsync(request);

        if (resultado is null)
        {
            return Unauthorized(new
            {
                mensaje = "Usuario o contraseña incorrectos."
            });
        }

        return Ok(resultado);
    }
}
