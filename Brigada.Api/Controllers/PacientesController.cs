using Brigada.Application.DTOs.Pacientes;
using Brigada.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Brigada.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PacientesController : ControllerBase
{
    private readonly IPacienteService _pacienteService;

    public PacientesController(IPacienteService pacienteService)
    {
        _pacienteService = pacienteService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PacienteResponse>>> ObtenerTodos()
    {
        var pacientes = await _pacienteService.ObtenerTodosAsync();
        return Ok(pacientes);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PacienteResponse>> ObtenerPorId(Guid id)
    {
        var paciente = await _pacienteService.ObtenerPorIdAsync(id);

        if (paciente == null)
            return NotFound(new { mensaje = "Paciente no encontrado." });

        return Ok(paciente);
    }

    [HttpPost]
    public async Task<ActionResult<PacienteResponse>> Crear(
        PacienteCreateRequest request)
    {
        try
        {
            var paciente = await _pacienteService.CrearAsync(request);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = paciente.Id },
                paciente
            );
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("comunidades")]
    public async Task<ActionResult<List<ComunidadResponse>>> ObtenerComunidades()
    {
        var comunidades =
            await _pacienteService.ObtenerComunidadesAsync();

        return Ok(comunidades);
    }
}
