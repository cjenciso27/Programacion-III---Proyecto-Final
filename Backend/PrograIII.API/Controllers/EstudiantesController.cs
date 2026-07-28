using Microsoft.AspNetCore.Mvc;
using PrograIII.API.Services;

namespace PrograIII.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstudiantesController : ControllerBase
{
    private readonly EstudianteService _svc;
    public EstudiantesController(EstudianteService svc) => _svc = svc;

    [HttpGet]
    public IActionResult GetAll() => Ok(_svc.ObtenerTodos());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var est = _svc.ObtenerPorId(id);
        return est is null ? NotFound($"Estudiante {id} no encontrado.") : Ok(est);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CrearEstudianteDto dto)
    {
        try
        {
            var nuevo = _svc.Crear(dto.Nombre, dto.Email, dto.Carrera);
            return CreatedAtAction(nameof(GetById), new { id = nuevo.Id }, nuevo);
        }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] CrearEstudianteDto dto)
    {
        bool ok = _svc.Actualizar(id, dto.Nombre, dto.Email, dto.Carrera);
        return ok ? NoContent() : NotFound($"Estudiante {id} no encontrado.");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        bool ok = _svc.Eliminar(id);
        return ok ? NoContent() : NotFound($"Estudiante {id} no encontrado.");
    }
}

public record CrearEstudianteDto(string Nombre, string Email, string Carrera);
