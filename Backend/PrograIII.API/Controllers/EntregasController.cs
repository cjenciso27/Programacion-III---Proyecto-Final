using Microsoft.AspNetCore.Mvc;
using PrograIII.API.Models;
using PrograIII.API.Services;

namespace PrograIII.API.Controllers;

/// <summary>
/// Módulo 1: Endpoints para gestión de entregas, cálculo de notas y transiciones de estado.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class EntregasController : ControllerBase
{
    private readonly EntregaService _svc;
    public EntregasController(EntregaService svc) => _svc = svc;

    /// <summary>GET /api/entregas – Lista todas las entregas.</summary>
    [HttpGet]
    public IActionResult GetAll() => Ok(_svc.ObtenerTodas());

    /// <summary>GET /api/entregas/{id} – Obtiene una entrega por ID.</summary>
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var entrega = _svc.ObtenerPorId(id);
        return entrega is null ? NotFound($"Entrega {id} no encontrada.") : Ok(entrega);
    }

    /// <summary>GET /api/entregas/estudiante/{estudianteId} – Entregas de un estudiante.</summary>
    [HttpGet("estudiante/{estudianteId}")]
    public IActionResult GetByEstudiante(int estudianteId) =>
        Ok(_svc.ObtenerPorEstudiante(estudianteId));

    /// <summary>GET /api/entregas/tarea/{tareaId} – Entregas de una tarea.</summary>
    [HttpGet("tarea/{tareaId}")]
    public IActionResult GetByTarea(int tareaId) =>
        Ok(_svc.ObtenerPorTarea(tareaId));

    /// <summary>
    /// GET /api/entregas/{id}/nota – MÓDULO 1: Nota original vs nota con penalización.
    /// </summary>
    [HttpGet("{id}/nota")]
    public IActionResult GetNota(int id)
    {
        var resultado = _svc.CalcularNotaFinal(id);
        return resultado is null
            ? NotFound($"No se encontró la entrega {id}.")
            : Ok(resultado);
    }

    /// <summary>POST /api/entregas – Crea una nueva entrega.</summary>
    [HttpPost]
    public IActionResult Create([FromBody] CrearEntregaDto dto)
    {
        try
        {
            var nueva = _svc.CrearEntrega(dto.TareaId, dto.EstudianteId, dto.PuntajeObtenido);
            return CreatedAtAction(nameof(GetById), new { id = nueva.Id }, nueva);
        }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    /// <summary>
    /// PUT /api/entregas/{id}/estado – MÓDULO 1: Cambia el estado con validación de transición.
    /// </summary>
    [HttpPut("{id}/estado")]
    public IActionResult CambiarEstado(int id, [FromBody] CambiarEstadoDto dto)
    {
        var (exito, mensaje) = _svc.CambiarEstado(id, dto.NuevoEstado);
        return exito ? Ok(new { mensaje }) : BadRequest(new { mensaje });
    }
}

public record CrearEntregaDto(int TareaId, int EstudianteId, double PuntajeObtenido);
public record CambiarEstadoDto(EstadoEntrega NuevoEstado);
