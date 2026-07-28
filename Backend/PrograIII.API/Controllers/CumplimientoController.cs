using Microsoft.AspNetCore.Mvc;
using PrograIII.API.Services;

namespace PrograIII.API.Controllers;

/// <summary>
/// Módulo 2: Endpoints para evaluación de cumplimiento académico,
/// métricas individuales, comparativa grupal y alertas de riesgo.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CumplimientoController : ControllerBase
{
    private readonly CumplimientoService _svc;
    public CumplimientoController(CumplimientoService svc) => _svc = svc;

    /// <summary>
    /// GET /api/cumplimiento/estudiante/{estudianteId}/curso/{cursoId}
    /// MÓDULO 2A: Avance individual de un estudiante en un curso.
    /// </summary>
    [HttpGet("estudiante/{estudianteId}/curso/{cursoId}")]
    public IActionResult GetAvanceIndividual(int estudianteId, int cursoId)
    {
        var resultado = _svc.CalcularAvanceEstudiante(estudianteId, cursoId);
        return resultado is null
            ? NotFound("No se encontró el estudiante o el curso.")
            : Ok(resultado);
    }

    /// <summary>
    /// GET /api/cumplimiento/curso/{cursoId}
    /// MÓDULO 2B: Comparativa grupal de todos los estudiantes en un curso (ranking).
    /// </summary>
    [HttpGet("curso/{cursoId}")]
    public IActionResult GetComparativaGrupal(int cursoId) =>
        Ok(_svc.ComparativaGrupal(cursoId));

    /// <summary>
    /// GET /api/cumplimiento/riesgo/{cursoId}
    /// MÓDULO 2C: Identifica estudiantes en riesgo académico (avance &lt; 60%).
    /// </summary>
    [HttpGet("riesgo/{cursoId}")]
    public IActionResult GetEstudiantesEnRiesgo(int cursoId) =>
        Ok(_svc.IdentificarEstudiantesEnRiesgo(cursoId));
}
