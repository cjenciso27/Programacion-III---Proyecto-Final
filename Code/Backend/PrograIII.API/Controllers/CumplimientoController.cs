using Microsoft.AspNetCore.Mvc;
using PrograIIISolucion.Logica;

namespace PrograIII.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CumplimientoController : ControllerBase
{
    private readonly ICumplimientoSystem _cumplimientoSystem;

    public CumplimientoController(ICumplimientoSystem cumplimientoSystem)
    {
        _cumplimientoSystem = cumplimientoSystem;
    }

    [HttpGet("estudiante/{estudianteId}/curso/{cursoId}")]
    public IActionResult GetAvanceIndividual(int estudianteId, int cursoId)
    {
        var resultado = _cumplimientoSystem.CalcularAvanceEstudiante(estudianteId, cursoId);
        return resultado is null
            ? NotFound("No se encontró el estudiante o el curso.")
            : Ok(resultado);
    }

    [HttpGet("curso/{cursoId}")]
    public IActionResult GetComparativa(int cursoId)
    {
        var comparativa = _cumplimientoSystem.CalcularAvanceCurso(cursoId);
        return Ok(comparativa);
    }
}
