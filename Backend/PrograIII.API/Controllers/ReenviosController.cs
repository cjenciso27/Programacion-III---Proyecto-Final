using Microsoft.AspNetCore.Mvc;
using PrograIII.API.Services;

namespace PrograIII.API.Controllers;

/// <summary>
/// Módulo 3: Endpoints para control de reenvíos, validación de intentos,
/// recálculo dinámico de penalización e historial de trazabilidad.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ReenviosController : ControllerBase
{
    private readonly ReenvioService _svc;
    public ReenviosController(ReenvioService svc) => _svc = svc;

    /// <summary>
    /// GET /api/reenvios/puede/{estudianteId}/{tareaId}
    /// MÓDULO 3A: Verifica si el estudiante puede reenviar la tarea.
    /// </summary>
    [HttpGet("puede/{estudianteId}/{tareaId}")]
    public IActionResult PuedeReenviar(int estudianteId, int tareaId) =>
        Ok(_svc.PuedeReenviar(estudianteId, tareaId));

    /// <summary>
    /// POST /api/reenvios/{estudianteId}/{tareaId}
    /// MÓDULO 3B: Ejecuta el reenvío con recálculo de penalización dinámica.
    /// </summary>
    [HttpPost("{estudianteId}/{tareaId}")]
    public IActionResult Reenviar(int estudianteId, int tareaId, [FromBody] ReenviarDto dto)
    {
        try
        {
            var resultado = _svc.Reenviar(estudianteId, tareaId, dto.NuevoPuntaje);
            return Ok(resultado);
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    /// <summary>
    /// GET /api/reenvios/historial/{estudianteId}/{tareaId}
    /// MÓDULO 3C: Historial completo de una entrega (trazabilidad).
    /// </summary>
    [HttpGet("historial/{estudianteId}/{tareaId}")]
    public IActionResult GetHistorial(int estudianteId, int tareaId)
    {
        var historial = _svc.ObtenerHistorial(estudianteId, tareaId);
        return historial is null
            ? NotFound("No se encontró la entrega para ese estudiante y tarea.")
            : Ok(historial);
    }
}

public record ReenviarDto(double NuevoPuntaje);
