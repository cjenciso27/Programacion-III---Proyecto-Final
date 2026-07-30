using Microsoft.AspNetCore.Mvc;
using PrograIII.API.Services;

namespace PrograIII.API.Controllers;

/// <summary>
/// Módulo 2: Endpoints para evaluación de cumplimiento académico.
/// Solo expone el avance individual (tareas entregadas vs total del curso).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CumplimientoController : ControllerBase
{
    private readonly CumplimientoService _svc;
    public CumplimientoController(CumplimientoService svc) => _svc = svc;

    /// <summary>
    /// GET /api/cumplimiento/estudiante/{estudianteId}/curso/{cursoId}
    /// Retorna el avance individual de un estudiante en un curso:
    /// porcentaje de tareas entregadas y nota promedio ponderada.
    /// </summary>
    [HttpGet("estudiante/{estudianteId}/curso/{cursoId}")]
    public IActionResult GetAvanceIndividual(int estudianteId, int cursoId)
    {
        var resultado = _svc.CalcularAvanceEstudiante(estudianteId, cursoId);
        return resultado is null
            ? NotFound("No se encontró el estudiante o el curso.")
            : Ok(resultado);
    }
}
