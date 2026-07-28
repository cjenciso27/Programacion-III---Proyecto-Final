using PrograIII.API.Models;

namespace PrograIII.API.Services;

/// <summary>
/// Módulo 2: Evaluación de cumplimiento académico por estudiante y por grupo.
/// Calcula porcentajes de avance, ranking y alerta de estudiantes en riesgo.
/// </summary>
public class CumplimientoService
{
    // ─── CONSTANTE: umbral de riesgo ─────────────────────────────────
    public const double UmbralRiesgo      = 60.0;  // < 60% → en riesgo
    public const double UmbralAdvertencia = 75.0;  // < 75% → advertencia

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

    // ─── MÓDULO 2A: AVANCE INDIVIDUAL ────────────────────────────────

    /// <summary>
    /// Calcula el avance de un estudiante en un curso específico:
    /// cuántas tareas entregó vs cuántas existen, y su nota promedio ponderada.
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

        // Porcentaje de tareas entregadas (incluyendo cualquier estado excepto Pendiente)
        int tareasEntregadas = entregasEst.Count(e => e.Estado != EstadoEntrega.Pendiente);
        double porcentajeEntregas = tareasCurso.Count > 0
            ? (tareasEntregadas / (double)tareasCurso.Count) * 100.0
            : 0;

        // Nota promedio ponderada (solo tareas que tienen puntaje)
        double notaPromedio = 0;
        if (entregasEst.Any())
        {
            double sumaNotas    = entregasEst.Sum(e => e.PuntajeObtenido);
            notaPromedio        = sumaNotas / tareasCurso.Count; // sobre el total de tareas
        }

        // Nivel de riesgo
        NivelRiesgo riesgo = porcentajeEntregas < UmbralRiesgo
            ? NivelRiesgo.EnRiesgo
            : porcentajeEntregas < UmbralAdvertencia
                ? NivelRiesgo.Advertencia
                : NivelRiesgo.Seguro;

        return new AvanceEstudiante
        {
            EstudianteId        = estudianteId,
            NombreEstudiante    = estudiante.Nombre,
            CursoId             = cursoId,
            NombreCurso         = curso.Nombre,
            TotalTareas         = tareasCurso.Count,
            TareasEntregadas    = tareasEntregadas,
            PorcentajeAvance    = Math.Round(porcentajeEntregas, 2),
            NotaPromedio        = Math.Round(notaPromedio, 2),
            NivelRiesgo         = riesgo,
            DetalleEntregas     = entregasEst.Select(e =>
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

    // ─── MÓDULO 2B: COMPARATIVA GRUPAL ───────────────────────────────

    /// <summary>
    /// Genera el ranking de todos los estudiantes en un curso,
    /// ordenados de mayor a menor avance.
    /// </summary>
    public List<AvanceEstudiante> ComparativaGrupal(int cursoId)
    {
        var resultado = _estudiantes
            .Select(est => CalcularAvanceEstudiante(est.Id, cursoId))
            .Where(a => a is not null)
            .Cast<AvanceEstudiante>()
            .OrderByDescending(a => a.NotaPromedio)
            .ThenByDescending(a => a.PorcentajeAvance)
            .ToList();

        // Asignar posición en ranking
        for (int i = 0; i < resultado.Count; i++)
            resultado[i].PosicionRanking = i + 1;

        return resultado;
    }

    // ─── MÓDULO 2C: ESTUDIANTES EN RIESGO ────────────────────────────

    /// <summary>
    /// Identifica estudiantes con porcentaje de avance por debajo del umbral (< 60%).
    /// </summary>
    public List<EstudianteEnRiesgo> IdentificarEstudiantesEnRiesgo(int cursoId)
    {
        var comparativa = ComparativaGrupal(cursoId);
        return comparativa
            .Where(a => a.NivelRiesgo != NivelRiesgo.Seguro)
            .Select(a => new EstudianteEnRiesgo
            {
                EstudianteId     = a.EstudianteId,
                NombreEstudiante = a.NombreEstudiante,
                CursoId          = cursoId,
                NombreCurso      = a.NombreCurso,
                PorcentajeAvance = a.PorcentajeAvance,
                NotaPromedio     = a.NotaPromedio,
                NivelRiesgo      = a.NivelRiesgo,
                TareasEntregadas = a.TareasEntregadas,
                TotalTareas      = a.TotalTareas,
                MensajeAlerta    = GenerarMensajeAlerta(a)
            })
            .OrderBy(r => r.PorcentajeAvance) // más críticos primero
            .ToList();
    }

    private static string GenerarMensajeAlerta(AvanceEstudiante avance) =>
        avance.NivelRiesgo switch
        {
            NivelRiesgo.EnRiesgo      => $"⚠️ RIESGO: Solo ha entregado {avance.TareasEntregadas}/{avance.TotalTareas} tareas ({avance.PorcentajeAvance}%). Requiere atención inmediata.",
            NivelRiesgo.Advertencia   => $"🔶 ADVERTENCIA: Ha entregado {avance.TareasEntregadas}/{avance.TotalTareas} tareas ({avance.PorcentajeAvance}%). Rendimiento por debajo del estándar.",
            _                         => string.Empty
        };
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
    public int    PosicionRanking  { get; set; }
    public NivelRiesgo NivelRiesgo { get; set; }
    public List<DetalleEntregaResumen> DetalleEntregas { get; set; } = new();
}

public class EstudianteEnRiesgo
{
    public int    EstudianteId     { get; set; }
    public string NombreEstudiante { get; set; } = string.Empty;
    public int    CursoId          { get; set; }
    public string NombreCurso      { get; set; } = string.Empty;
    public double PorcentajeAvance { get; set; }
    public double NotaPromedio     { get; set; }
    public NivelRiesgo NivelRiesgo { get; set; }
    public int    TareasEntregadas { get; set; }
    public int    TotalTareas      { get; set; }
    public string MensajeAlerta    { get; set; } = string.Empty;
}
