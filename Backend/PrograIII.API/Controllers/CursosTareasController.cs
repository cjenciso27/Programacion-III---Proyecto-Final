using Microsoft.AspNetCore.Mvc;
using PrograIII.API.Services;

namespace PrograIII.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CursosController : ControllerBase
{
    private readonly CursoService _svc;
    public CursosController(CursoService svc) => _svc = svc;

    [HttpGet]
    public IActionResult GetAll() => Ok(_svc.ObtenerTodos());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var curso = _svc.ObtenerPorId(id);
        return curso is null ? NotFound($"Curso {id} no encontrado.") : Ok(curso);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CrearCursoDto dto)
    {
        var nuevo = _svc.Crear(dto.Nombre, dto.Descripcion, dto.CreditosMax);
        return CreatedAtAction(nameof(GetById), new { id = nuevo.Id }, nuevo);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] CrearCursoDto dto)
    {
        bool ok = _svc.Actualizar(id, dto.Nombre, dto.Descripcion, dto.CreditosMax);
        return ok ? NoContent() : NotFound($"Curso {id} no encontrado.");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        bool ok = _svc.Eliminar(id);
        return ok ? NoContent() : NotFound($"Curso {id} no encontrado.");
    }
}

[ApiController]
[Route("api/[controller]")]
public class TareasController : ControllerBase
{
    private readonly TareaService _svc;
    public TareasController(TareaService svc) => _svc = svc;

    [HttpGet]
    public IActionResult GetAll() => Ok(_svc.ObtenerTodas());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var tarea = _svc.ObtenerPorId(id);
        return tarea is null ? NotFound($"Tarea {id} no encontrada.") : Ok(tarea);
    }

    [HttpGet("curso/{cursoId}")]
    public IActionResult GetByCurso(int cursoId) => Ok(_svc.ObtenerPorCurso(cursoId));

    [HttpPost]
    public IActionResult Create([FromBody] CrearTareaDto dto)
    {
        var nueva = _svc.Crear(dto.CursoId, dto.Titulo, dto.Descripcion,
                               dto.FechaLimite, dto.PuntajeMaximo, dto.PorcentajeCurso);
        return CreatedAtAction(nameof(GetById), new { id = nueva.Id }, nueva);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] ActualizarTareaDto dto)
    {
        bool ok = _svc.Actualizar(id, dto.Titulo, dto.Descripcion,
                                  dto.FechaLimite, dto.PuntajeMaximo, dto.PorcentajeCurso);
        return ok ? NoContent() : NotFound($"Tarea {id} no encontrada.");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        bool ok = _svc.Eliminar(id);
        return ok ? NoContent() : NotFound($"Tarea {id} no encontrada.");
    }
}

public record CrearCursoDto(string Nombre, string Descripcion, int CreditosMax);
public record CrearTareaDto(int CursoId, string Titulo, string Descripcion,
                            DateTime FechaLimite, double PuntajeMaximo, double PorcentajeCurso);
public record ActualizarTareaDto(string Titulo, string Descripcion,
                                 DateTime FechaLimite, double PuntajeMaximo, double PorcentajeCurso);
