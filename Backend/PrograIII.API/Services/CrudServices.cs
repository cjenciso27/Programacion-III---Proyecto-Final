using PrograIII.API.Models;

namespace PrograIII.API.Services;

public class EstudianteService
{
    private readonly List<Estudiante> _estudiantes;
    public EstudianteService(List<Estudiante> estudiantes) => _estudiantes = estudiantes;

    public List<Estudiante> ObtenerTodos() => _estudiantes;
    public Estudiante? ObtenerPorId(int id) => _estudiantes.FirstOrDefault(e => e.Id == id);

    public Estudiante Crear(string nombre, string email, string carrera)
    {
        if (_estudiantes.Any(e => e.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Ya existe un estudiante con ese email.");

        var nuevo = new Estudiante
        {
            Id      = _estudiantes.Count == 0 ? 1 : _estudiantes.Max(e => e.Id) + 1,
            Nombre  = nombre,
            Email   = email,
            Carrera = carrera
        };
        _estudiantes.Add(nuevo);
        return nuevo;
    }

    public bool Actualizar(int id, string nombre, string email, string carrera)
    {
        var est = _estudiantes.FirstOrDefault(e => e.Id == id);
        if (est is null) return false;
        est.Nombre  = nombre;
        est.Email   = email;
        est.Carrera = carrera;
        return true;
    }

    public bool Eliminar(int id)
    {
        var est = _estudiantes.FirstOrDefault(e => e.Id == id);
        if (est is null) return false;
        _estudiantes.Remove(est);
        return true;
    }
}

public class CursoService
{
    private readonly List<Curso> _cursos;
    public CursoService(List<Curso> cursos) => _cursos = cursos;

    public List<Curso> ObtenerTodos() => _cursos;
    public Curso? ObtenerPorId(int id) => _cursos.FirstOrDefault(c => c.Id == id);

    public Curso Crear(string nombre, string descripcion, int creditosMax)
    {
        var nuevo = new Curso
        {
            Id          = _cursos.Count == 0 ? 1 : _cursos.Max(c => c.Id) + 1,
            Nombre      = nombre,
            Descripcion = descripcion,
            CreditosMax = creditosMax
        };
        _cursos.Add(nuevo);
        return nuevo;
    }

    public bool Actualizar(int id, string nombre, string descripcion, int creditosMax)
    {
        var curso = _cursos.FirstOrDefault(c => c.Id == id);
        if (curso is null) return false;
        curso.Nombre      = nombre;
        curso.Descripcion = descripcion;
        curso.CreditosMax = creditosMax;
        return true;
    }

    public bool Eliminar(int id)
    {
        var curso = _cursos.FirstOrDefault(c => c.Id == id);
        if (curso is null) return false;
        _cursos.Remove(curso);
        return true;
    }
}

public class TareaService
{
    private readonly List<Tarea> _tareas;
    public TareaService(List<Tarea> tareas) => _tareas = tareas;

    public List<Tarea> ObtenerTodas()               => _tareas;
    public List<Tarea> ObtenerPorCurso(int cursoId) => _tareas.Where(t => t.CursoId == cursoId).ToList();
    public Tarea? ObtenerPorId(int id)              => _tareas.FirstOrDefault(t => t.Id == id);

    public Tarea Crear(int cursoId, string titulo, string descripcion,
                       DateTime fechaLimite, double puntajeMax, double porcentaje)
    {
        var nueva = new Tarea
        {
            Id              = _tareas.Count == 0 ? 1 : _tareas.Max(t => t.Id) + 1,
            CursoId         = cursoId,
            Titulo          = titulo,
            Descripcion     = descripcion,
            FechaLimite     = fechaLimite,
            PuntajeMaximo   = puntajeMax,
            PorcentajeCurso = porcentaje
        };
        _tareas.Add(nueva);
        return nueva;
    }

    public bool Actualizar(int id, string titulo, string descripcion,
                           DateTime fechaLimite, double puntajeMax, double porcentaje)
    {
        var tarea = _tareas.FirstOrDefault(t => t.Id == id);
        if (tarea is null) return false;
        tarea.Titulo          = titulo;
        tarea.Descripcion     = descripcion;
        tarea.FechaLimite     = fechaLimite;
        tarea.PuntajeMaximo   = puntajeMax;
        tarea.PorcentajeCurso = porcentaje;
        return true;
    }

    public bool Eliminar(int id)
    {
        var tarea = _tareas.FirstOrDefault(t => t.Id == id);
        if (tarea is null) return false;
        _tareas.Remove(tarea);
        return true;
    }
}
