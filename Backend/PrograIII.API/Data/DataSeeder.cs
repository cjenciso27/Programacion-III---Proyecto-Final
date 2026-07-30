using PrograIII.API.Models;

namespace PrograIII.API.Data;

/// <summary>
/// Inicializa las listas estáticas con datos de prueba (mocks).
/// Se ejecuta al levantar la aplicación en Program.cs.
/// </summary>
public static class DataSeeder
{
    public static void Seed(
        List<Estudiante> estudiantes,
        List<Curso> cursos,
        List<Tarea> tareas,
        List<Entrega> entregas)
    {
        // ─── ESTUDIANTES ────────────────────────────────────────────────
        estudiantes.AddRange(new[]
        {
            new Estudiante { Id = 1, Nombre = "Charlie Ramírez",   Email = "charlie@uia.ac.cr",  Carrera = "Ing. Software" },
            new Estudiante { Id = 2, Nombre = "Jorge Méndez",      Email = "jorge@uia.ac.cr",    Carrera = "Ing. Software" },
            new Estudiante { Id = 3, Nombre = "Jean Castro",        Email = "jean@uia.ac.cr",     Carrera = "Ing. Software" },
            new Estudiante { Id = 4, Nombre = "Jaime Solano",      Email = "jaime@uia.ac.cr",    Carrera = "Ing. Software" },
            new Estudiante { Id = 5, Nombre = "Jostyn Vargas",     Email = "jostyn@uia.ac.cr",   Carrera = "Ing. Software" },
            new Estudiante { Id = 6, Nombre = "Jose Pérez",        Email = "jose@uia.ac.cr",     Carrera = "Ing. Software" },
            new Estudiante { Id = 7, Nombre = "Fabian Mora",       Email = "fabian@uia.ac.cr",   Carrera = "Ing. Software" },
        });

        // ─── CURSOS ─────────────────────────────────────────────────────
        cursos.AddRange(new[]
        {
            new Curso { Id = 1, Nombre = "Programación III",     Descripcion = "Desarrollo Full-Stack con C# y React",       CreditosMax = 4 },
            new Curso { Id = 2, Nombre = "Base de Datos II",     Descripcion = "Diseño avanzado de bases de datos relacionales", CreditosMax = 3 },
            new Curso { Id = 3, Nombre = "Algoritmos Avanzados", Descripcion = "Estructuras de datos y complejidad algorítmica", CreditosMax = 3 },
        });

        // ─── TAREAS ─────────────────────────────────────────────────────
        var hoy = DateTime.Today;
        tareas.AddRange(new[]
        {
            // Curso 1 – Programación III
            new Tarea { Id = 1, CursoId = 1, Titulo = "API REST con C#",        Descripcion = "Crear una API REST básica con .NET",              FechaLimite = hoy.AddDays(-10), PuntajeMaximo = 100, PorcentajeCurso = 20 },
            new Tarea { Id = 2, CursoId = 1, Titulo = "SPA con React",           Descripcion = "Implementar SPA usando React + Vite",             FechaLimite = hoy.AddDays(-3),  PuntajeMaximo = 100, PorcentajeCurso = 25 },
            new Tarea { Id = 3, CursoId = 1, Titulo = "Integración Frontend-Backend", Descripcion = "Conectar React con el API REST",            FechaLimite = hoy.AddDays(7),   PuntajeMaximo = 100, PorcentajeCurso = 30 },
            new Tarea { Id = 4, CursoId = 1, Titulo = "Proyecto Final",          Descripcion = "Entrega del proyecto integrador completo",        FechaLimite = hoy.AddDays(20),  PuntajeMaximo = 100, PorcentajeCurso = 25 },

            // Curso 2 – Base de Datos II
            new Tarea { Id = 5, CursoId = 2, Titulo = "Normalización",          Descripcion = "Aplicar FN1, FN2 y FN3 a un esquema",             FechaLimite = hoy.AddDays(-15), PuntajeMaximo = 100, PorcentajeCurso = 30 },
            new Tarea { Id = 6, CursoId = 2, Titulo = "Procedimientos Almacenados", Descripcion = "Crear stored procedures complejos",           FechaLimite = hoy.AddDays(-5),  PuntajeMaximo = 100, PorcentajeCurso = 35 },
            new Tarea { Id = 7, CursoId = 2, Titulo = "Optimización de Consultas", Descripcion = "Analizar y optimizar queries con índices",     FechaLimite = hoy.AddDays(10),  PuntajeMaximo = 100, PorcentajeCurso = 35 },

            // Curso 3 – Algoritmos
            new Tarea { Id = 8, CursoId = 3, Titulo = "Árboles Binarios",       Descripcion = "Implementar BST con operaciones CRUD",            FechaLimite = hoy.AddDays(-20), PuntajeMaximo = 100, PorcentajeCurso = 25 },
            new Tarea { Id = 9, CursoId = 3, Titulo = "Grafos y Rutas",         Descripcion = "Algoritmo de Dijkstra e implementación de grafos", FechaLimite = hoy.AddDays(-8),  PuntajeMaximo = 100, PorcentajeCurso = 35 },
            new Tarea { Id = 10, CursoId = 3, Titulo = "Programación Dinámica", Descripcion = "Resolver problemas con memoización y tabulación",  FechaLimite = hoy.AddDays(5),   PuntajeMaximo = 100, PorcentajeCurso = 40 },
        });

        // ─── ENTREGAS (mock variadas con distintos estados) ──────────────
        int entregaId = 1;

        // Charlie – buen rendimiento
        entregas.Add(CrearEntrega(entregaId++, 1, 1, hoy.AddDays(-10), 90, EstadoEntrega.Aprobada,   0)); // Tarea 1: a tiempo
        entregas.Add(CrearEntrega(entregaId++, 2, 1, hoy.AddDays(-1),  75, EstadoEntrega.Atrasada,   0)); // Tarea 2: 2 días tarde
        // Tarea 3 y 4: pendiente

        // Jorge – rendimiento medio, con reenvíos
        var entregaJorge1 = CrearEntrega(entregaId++, 1, 2, hoy.AddDays(-9), 55, EstadoEntrega.Reenviada, 1);
        entregaJorge1.Historial.Add(new HistorialEntrega
        {
            Id = 1, EntregaId = entregaJorge1.Id, Fecha = hoy.AddDays(-12),
            EstadoAnterior = EstadoEntrega.Pendiente, EstadoNuevo = EstadoEntrega.Atrasada,
            Descripcion = "Primera entrega con atraso", PuntajeRegistrado = 40, IntentosAlMomento = 0
        });
        entregaJorge1.Historial.Add(new HistorialEntrega
        {
            Id = 2, EntregaId = entregaJorge1.Id, Fecha = hoy.AddDays(-9),
            EstadoAnterior = EstadoEntrega.Atrasada, EstadoNuevo = EstadoEntrega.Reenviada,
            Descripcion = "Reenvío con correcciones", PuntajeRegistrado = 55, IntentosAlMomento = 1
        });
        entregas.Add(entregaJorge1);
        entregas.Add(CrearEntrega(entregaId++, 2, 2, hoy.AddDays(-4), 68, EstadoEntrega.Atrasada, 0)); // 1 día tarde

        // Jean – bajo rendimiento, en riesgo
        entregas.Add(CrearEntrega(entregaId++, 1, 3, hoy.AddDays(-5), 40, EstadoEntrega.Rechazada, 0));
        // Jean no entregó tarea 2

        // Jaime – rendimiento alto
        entregas.Add(CrearEntrega(entregaId++, 1, 4, hoy.AddDays(-10), 95, EstadoEntrega.Aprobada, 0));
        entregas.Add(CrearEntrega(entregaId++, 2, 4, hoy.AddDays(-3),  88, EstadoEntrega.Aprobada, 0));

        // Jostyn – rendimiento medio-alto
        entregas.Add(CrearEntrega(entregaId++, 1, 5, hoy.AddDays(-10), 78, EstadoEntrega.Aprobada, 0));
        entregas.Add(CrearEntrega(entregaId++, 2, 5, hoy.AddDays(-2),  72, EstadoEntrega.Atrasada, 0)); // 1 día tarde

        // Jose – con 2 reenvíos en tarea 1
        var entregaJose1 = CrearEntrega(entregaId++, 1, 6, hoy.AddDays(-8), 65, EstadoEntrega.Reenviada, 2);
        entregaJose1.Historial.Add(new HistorialEntrega
        {
            Id = 3, EntregaId = entregaJose1.Id, Fecha = hoy.AddDays(-12),
            EstadoAnterior = EstadoEntrega.Pendiente, EstadoNuevo = EstadoEntrega.Atrasada,
            Descripcion = "Entrega inicial con muchos errores", PuntajeRegistrado = 30, IntentosAlMomento = 0
        });
        entregaJose1.Historial.Add(new HistorialEntrega
        {
            Id = 4, EntregaId = entregaJose1.Id, Fecha = hoy.AddDays(-10),
            EstadoAnterior = EstadoEntrega.Atrasada, EstadoNuevo = EstadoEntrega.Reenviada,
            Descripcion = "Primer reenvío", PuntajeRegistrado = 50, IntentosAlMomento = 1
        });
        entregaJose1.Historial.Add(new HistorialEntrega
        {
            Id = 5, EntregaId = entregaJose1.Id, Fecha = hoy.AddDays(-8),
            EstadoAnterior = EstadoEntrega.Reenviada, EstadoNuevo = EstadoEntrega.Reenviada,
            Descripcion = "Segundo reenvío con mejoras", PuntajeRegistrado = 65, IntentosAlMomento = 2
        });
        entregas.Add(entregaJose1);

        // Fabian – en riesgo, no ha entregado nada en Prog III
        // (no tiene entregas para Curso 1 – este es el caso de riesgo severo)
    }

    private static Entrega CrearEntrega(int id, int tareaId, int estudianteId,
        DateTime fechaEntrega, double puntaje, EstadoEntrega estado, int intentos)
    {
        return new Entrega
        {
            Id          = id,
            TareaId     = tareaId,
            EstudianteId = estudianteId,
            FechaEntrega = fechaEntrega,
            PuntajeObtenido = puntaje,
            NotaFinal   = puntaje,
            Estado      = estado,
            Intentos    = intentos,
            Historial   = new List<HistorialEntrega>()
        };
    }
}
