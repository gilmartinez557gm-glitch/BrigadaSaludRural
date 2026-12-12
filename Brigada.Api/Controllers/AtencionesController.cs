using System.Security.Claims;
using Brigada.Application.DTOs.Atenciones;
using Brigada.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Brigada.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AtencionesController : ControllerBase
{
    private readonly IAtencionService _service;
    public AtencionesController(IAtencionService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<AtencionResponse>>> Obtener([FromQuery] Guid? pacienteId)
        => Ok(await _service.ObtenerAsync(pacienteId));

    [HttpPost]
    public async Task<ActionResult<AtencionResponse>> Crear([FromBody] AtencionCreateRequest request)
    {
        var idTexto = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!int.TryParse(idTexto, out var usuarioId))
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario autenticado." });

        try
        {
            var resultado = await _service.CrearAsync(request, usuarioId);
            if (resultado is null)
                return NotFound(new { mensaje = "Paciente no encontrado." });
            return CreatedAtAction(nameof(Obtener), new { pacienteId = resultado.PacienteId }, resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}
