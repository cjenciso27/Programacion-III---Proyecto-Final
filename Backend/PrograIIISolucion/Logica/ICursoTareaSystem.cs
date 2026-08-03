using PrograIIISolucion.Data.Models;

namespace PrograIIISolucion.Logica
{
    public interface ICursoTareaSystem
    {
        // Cursos
        List<Curso>  ObtenerTodosCursos();
        Curso?       ObtenerCursoPorId(int id);
        Curso        CrearCurso(string nombre, string descripcion, int creditosMax, int totalTareasProyectadas);
        bool         ActualizarCurso(int id, string nombre, string descripcion, int creditosMax, int totalTareasProyectadas);
        bool         EliminarCurso(int id);

        // Tareas
        List<Tarea>  ObtenerTodasTareas();
        List<Tarea>  ObtenerTareasPorCurso(int cursoId);
        Tarea?       ObtenerTareaPorId(int id);
        Tarea        CrearTarea(int cursoId, string titulo, string descripcion,
                                DateTime fechaLimite, double puntajeMax, double porcentaje);
        bool         ActualizarTarea(int id, string titulo, string descripcion,
                                     DateTime fechaLimite, double puntajeMax, double porcentaje);
        bool         EliminarTarea(int id);
    }

    public class CursoTareaSystem : ICursoTareaSystem
    {
        private static int _nextCursoId = 4;
        private static int _nextTareaId = 11;
        private static readonly DateTime Hoy = DateTime.Today;

        private static List<Curso> _cursos = new List<Curso>
        {
            new Curso { Id = 1, Nombre = "Programación III",     Descripcion = "Desarrollo Full-Stack con C# y React",          CreditosMax = 4, TotalTareasProyectadas = 8 },
            new Curso { Id = 2, Nombre = "Base de Datos II",     Descripcion = "Diseño avanzado de bases de datos relacionales", CreditosMax = 3, TotalTareasProyectadas = 6 },
            new Curso { Id = 3, Nombre = "Algoritmos Avanzados", Descripcion = "Estructuras de datos y complejidad algorítmica", CreditosMax = 3, TotalTareasProyectadas = 5 },
        };

        private static List<Tarea> _tareas = new List<Tarea>
        {
            // Curso 1 – Programación III
            new Tarea { Id = 1,  CursoId = 1, Titulo = "API REST con C#",              Descripcion = "Crear una API REST básica con .NET",              FechaLimite = DateTime.Today.AddDays(-10), PuntajeMaximo = 100, PorcentajeCurso = 20 },
            new Tarea { Id = 2,  CursoId = 1, Titulo = "SPA con React",                Descripcion = "Implementar SPA usando React + Vite",             FechaLimite = DateTime.Today.AddDays(-3),  PuntajeMaximo = 100, PorcentajeCurso = 25 },
            new Tarea { Id = 3,  CursoId = 1, Titulo = "Integración Frontend-Backend", Descripcion = "Conectar React con el API REST",                  FechaLimite = DateTime.Today.AddDays(7),   PuntajeMaximo = 100, PorcentajeCurso = 30 },
            new Tarea { Id = 4,  CursoId = 1, Titulo = "Proyecto Final",               Descripcion = "Entrega del proyecto integrador completo",        FechaLimite = DateTime.Today.AddDays(20),  PuntajeMaximo = 100, PorcentajeCurso = 25 },
            // Curso 2 – Base de Datos II
            new Tarea { Id = 5,  CursoId = 2, Titulo = "Normalización",                Descripcion = "Aplicar FN1, FN2 y FN3 a un esquema",             FechaLimite = DateTime.Today.AddDays(-15), PuntajeMaximo = 100, PorcentajeCurso = 30 },
            new Tarea { Id = 6,  CursoId = 2, Titulo = "Procedimientos Almacenados",   Descripcion = "Crear stored procedures complejos",               FechaLimite = DateTime.Today.AddDays(-5),  PuntajeMaximo = 100, PorcentajeCurso = 35 },
            new Tarea { Id = 7,  CursoId = 2, Titulo = "Optimización de Consultas",    Descripcion = "Analizar y optimizar queries con índices",         FechaLimite = DateTime.Today.AddDays(10),  PuntajeMaximo = 100, PorcentajeCurso = 35 },
            // Curso 3 – Algoritmos
            new Tarea { Id = 8,  CursoId = 3, Titulo = "Árboles Binarios",             Descripcion = "Implementar BST con operaciones CRUD",             FechaLimite = DateTime.Today.AddDays(-20), PuntajeMaximo = 100, PorcentajeCurso = 25 },
            new Tarea { Id = 9,  CursoId = 3, Titulo = "Grafos y Rutas",               Descripcion = "Algoritmo de Dijkstra e implementación de grafos", FechaLimite = DateTime.Today.AddDays(-8),  PuntajeMaximo = 100, PorcentajeCurso = 35 },
            new Tarea { Id = 10, CursoId = 3, Titulo = "Programación Dinámica",        Descripcion = "Resolver problemas con memoización y tabulación",  FechaLimite = DateTime.Today.AddDays(5),   PuntajeMaximo = 100, PorcentajeCurso = 40 },
        };

        // ─── CURSOS ───────────────────────────────────────────────────────────────

        public List<Curso> ObtenerTodosCursos() => _cursos;

        public Curso? ObtenerCursoPorId(int id) =>
            _cursos.FirstOrDefault(c => c.Id == id);

        public Curso CrearCurso(string nombre, string descripcion, int creditosMax, int totalTareasProyectadas)
        {
            var nuevo = new Curso
            {
                Id          = _nextCursoId++,
                Nombre      = nombre,
                Descripcion = descripcion,
                CreditosMax = creditosMax,
                TotalTareasProyectadas = totalTareasProyectadas
            };
            _cursos.Add(nuevo);
            return nuevo;
        }

        public bool ActualizarCurso(int id, string nombre, string descripcion, int creditosMax, int totalTareasProyectadas)
        {
            var curso = _cursos.FirstOrDefault(c => c.Id == id);
            if (curso is null) return false;
            curso.Nombre      = nombre;
            curso.Descripcion = descripcion;
            curso.CreditosMax = creditosMax;
            curso.TotalTareasProyectadas = totalTareasProyectadas;
            return true;
        }

        public bool EliminarCurso(int id)
        {
            var curso = _cursos.FirstOrDefault(c => c.Id == id);
            if (curso is null) return false;
            
            _cursos.Remove(curso);
            
            // Eliminar tareas asociadas al curso (borrado en cascada manual)
            _tareas.RemoveAll(t => t.CursoId == id);
            
            return true;
        }

        // ─── TAREAS ───────────────────────────────────────────────────────────────

        public List<Tarea> ObtenerTodasTareas() => _tareas;

        public List<Tarea> ObtenerTareasPorCurso(int cursoId) =>
            _tareas.Where(t => t.CursoId == cursoId).ToList();

        public Tarea? ObtenerTareaPorId(int id) =>
            _tareas.FirstOrDefault(t => t.Id == id);

        public Tarea CrearTarea(int cursoId, string titulo, string descripcion,
                                DateTime fechaLimite, double puntajeMax, double porcentaje)
        {
            var curso = _cursos.FirstOrDefault(c => c.Id == cursoId);
            if (curso != null)
            {
                int tareasActuales = _tareas.Count(t => t.CursoId == cursoId);
                if (tareasActuales >= curso.TotalTareasProyectadas)
                {
                    throw new InvalidOperationException($"No se pueden crear más tareas. El curso ya alcanzó su límite proyectado de {curso.TotalTareasProyectadas} tareas.");
                }
            }

            var nueva = new Tarea
            {
                Id              = _nextTareaId++,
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

        public bool ActualizarTarea(int id, string titulo, string descripcion,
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

        public bool EliminarTarea(int id)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (tarea is null) return false;
            _tareas.Remove(tarea);
            return true;
        }
    }
}
