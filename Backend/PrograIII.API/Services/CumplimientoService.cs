using PrograIII.API.Models;

namespace PrograIII.API.Services;

/// <summary>
/// Módulo 2: Evaluación de cumplimiento académico por estudiante.
/// Calcula el porcentaje de avance basado en tareas entregadas vs total de tareas del curso.
/// No realiza comparaciones con otros estudiantes ni cambia el estado según promedios grupales.
/// </summary>
public class CumplimientoService
{
    private readonly List<Estudiante> _estudiantes;
    private readonly List<Curso>      _cursos;
    private readonly List<Tarea>      _tareas;
    private readonly List<Entrega>    _entregas;

    public CumplimientoService(
        List<Estudiante> estudiantes,
        List<Curso>      cursos,
        List<Tarea>      tareas,
        List<Entrega>    entregas)
    {
        _estudiantes = estudiantes;
        _cursos      = cursos;
        _tareas      = tareas;
        _entregas    = entregas;
    }

    // ─── MÓDULO 2: AVANCE INDIVIDUAL ──────────────────────────────

    /// <summary>
    /// Calcula el avance de un estudiante en un curso específico:
    /// cuántas tareas entregó vs cuántas existen en el curso, y su nota promedio ponderada.
    /// No se compara con el rendimiento de otros estudiantes.
    /// </summary>
    public AvanceEstudiante? CalcularAvanceEstudiante(int estudianteId, int cursoId)
    {
        var estudiante = _estudiantes.FirstOrDefault(e => e.Id == estudianteId);
        var curso      = _cursos.FirstOrDefault(c => c.Id == cursoId);
        if (estudiante is null || curso is null) return null;

        var tareasCurso  = _tareas.Where(t => t.CursoId == cursoId).ToList();
        if (!tareasCurso.Any()) return null;

        var entregasEst  = _entregas
            .Where(e => e.EstudianteId == estudianteId && tareasCurso.Any(t => t.Id == e.TareaId))
            .ToList();

        // Porcentaje de tareas entregadas (cualquier estado excepto Pendiente)
        int tareasEntregadas = entregasEst.Count(e => e.Estado != EstadoEntrega.Pendiente);
        double porcentajeAvance = tareasCurso.Count > 0
            ? (tareasEntregadas / (double)tareasCurso.Count) * 100.0
            : 0;

        // Nota promedio ponderada sobre el total de tareas del curso
        double notaPromedio = 0;
        if (entregasEst.Any())
        {
            double sumaNotas = entregasEst.Sum(e => e.PuntajeObtenido);
            notaPromedio     = sumaNotas / tareasCurso.Count;
        }

        return new AvanceEstudiante
        {
            EstudianteId     = estudianteId,
            NombreEstudiante = estudiante.Nombre,
            CursoId          = cursoId,
            NombreCurso      = curso.Nombre,
            TotalTareas      = tareasCurso.Count,
            TareasEntregadas = tareasEntregadas,
            PorcentajeAvance = Math.Round(porcentajeAvance, 2),
            NotaPromedio     = Math.Round(notaPromedio, 2),
            DetalleEntregas  = entregasEst.Select(e =>
            {
                var tarea = tareasCurso.First(t => t.Id == e.TareaId);
                return new DetalleEntregaResumen
                {
                    TareaId      = e.TareaId,
                    TituloTarea  = tarea.Titulo,
                    Estado       = e.Estado,
                    Puntaje      = e.PuntajeObtenido,
                    FechaEntrega = e.FechaEntrega
                };
            }).ToList()
        };
    }
}

// ─── DTOs ─────────────────────────────────────────────────────────────
public class DetalleEntregaResumen
{
    public int          TareaId      { get; set; }
    public string       TituloTarea  { get; set; } = string.Empty;
    public EstadoEntrega Estado      { get; set; }
    public double       Puntaje      { get; set; }
    public DateTime     FechaEntrega { get; set; }
}

public class AvanceEstudiante
{
    public int    EstudianteId     { get; set; }
    public string NombreEstudiante { get; set; } = string.Empty;
    public int    CursoId          { get; set; }
    public string NombreCurso      { get; set; } = string.Empty;
    public int    TotalTareas      { get; set; }
    public int    TareasEntregadas { get; set; }
    public double PorcentajeAvance { get; set; }
    public double NotaPromedio     { get; set; }
    public List<DetalleEntregaResumen> DetalleEntregas { get; set; } = new();
}
