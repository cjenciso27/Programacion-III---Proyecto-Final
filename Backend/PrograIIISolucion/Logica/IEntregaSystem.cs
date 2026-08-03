using PrograIIISolucion.Data.Models;

namespace PrograIIISolucion.Logica
{
    public interface IEntregaSystem
    {
        List<Entrega>   ObtenerTodas();
        Entrega?        ObtenerPorId(int id);
        List<Entrega>   ObtenerPorEstudiante(int estudianteId);
        List<Entrega>   ObtenerPorTarea(int tareaId);
        Entrega         CrearEntrega(int tareaId, int estudianteId, double puntaje);
        NotaResultado?  CalcularNotaFinal(int entregaId);
        (bool exito, string mensaje) CambiarEstado(int entregaId, EstadoEntrega nuevoEstado);

        IEnumerable<Entrega> FiltrarEntregas(int? estudianteId, int? cursoId, EstadoEntrega? estado);
    }

    public class EntregaSystem : IEntregaSystem
    {
        // ─── CONSTANTES DE PENALIZACIÓN POR RANGO ────────────────────────────────
        public const double PenalizacionRango1 = 5.0;   // 1–3 días de atraso
        public const double PenalizacionRango2 = 7.5;   // 4–6 días de atraso
        public const double PenalizacionRango3 = 10.0;  // 7 o más días de atraso
        public const double PuntajeMinimo      = 0.0;

        private static List<Entrega> _entregas = InicializarEntregas();

        private readonly ICursoTareaSystem _cursoTareaSystem;
        private readonly IEstudianteSystem _estudianteSystem;

        public EntregaSystem(ICursoTareaSystem cursoTareaSystem, IEstudianteSystem estudianteSystem)
        {
            _cursoTareaSystem = cursoTareaSystem;
            _estudianteSystem = estudianteSystem;
        }

        // ─── DATOS INICIALES ─────────────────────────────────────────────────────
        private static List<Entrega> InicializarEntregas()
        {
            var hoy      = DateTime.Today;
            var entregas = new List<Entrega>();
            int id       = 1;

            // Charlie – buen rendimiento
            entregas.Add(Crear(id++, 1, 1, hoy.AddDays(-10), 90, EstadoEntrega.Aprobada,  0));
            entregas.Add(Crear(id++, 2, 1, hoy.AddDays(-1),  75, EstadoEntrega.Atrasada,  0));

            // Jorge – rendimiento medio, con reenvío
            var e3 = Crear(id++, 1, 2, hoy.AddDays(-9), 55, EstadoEntrega.Reenviada, 1);
            e3.Historial.Add(new HistorialEntrega { Id = 1, EntregaId = e3.Id, Fecha = hoy.AddDays(-12), EstadoAnterior = EstadoEntrega.Pendiente, EstadoNuevo = EstadoEntrega.Atrasada,  Descripcion = "Primera entrega con atraso",    PuntajeRegistrado = 40, IntentosAlMomento = 0 });
            e3.Historial.Add(new HistorialEntrega { Id = 2, EntregaId = e3.Id, Fecha = hoy.AddDays(-9),  EstadoAnterior = EstadoEntrega.Atrasada,  EstadoNuevo = EstadoEntrega.Reenviada, Descripcion = "Reenvío con correcciones",      PuntajeRegistrado = 55, IntentosAlMomento = 1 });
            entregas.Add(e3);
            entregas.Add(Crear(id++, 2, 2, hoy.AddDays(-4), 68, EstadoEntrega.Atrasada, 0));

            // Jean – bajo rendimiento
            entregas.Add(Crear(id++, 1, 3, hoy.AddDays(-5), 40, EstadoEntrega.Rechazada, 0));

            // Jaime – rendimiento alto
            entregas.Add(Crear(id++, 1, 4, hoy.AddDays(-10), 95, EstadoEntrega.Aprobada, 0));
            entregas.Add(Crear(id++, 2, 4, hoy.AddDays(-3),  88, EstadoEntrega.Aprobada, 0));

            // Jostyn – rendimiento medio-alto
            entregas.Add(Crear(id++, 1, 5, hoy.AddDays(-10), 78, EstadoEntrega.Aprobada, 0));
            entregas.Add(Crear(id++, 2, 5, hoy.AddDays(-2),  72, EstadoEntrega.Atrasada, 0));

            // Jose – con 2 reenvíos
            var e10 = Crear(id++, 1, 6, hoy.AddDays(-8), 65, EstadoEntrega.Reenviada, 2);
            e10.Historial.Add(new HistorialEntrega { Id = 3, EntregaId = e10.Id, Fecha = hoy.AddDays(-12), EstadoAnterior = EstadoEntrega.Pendiente,  EstadoNuevo = EstadoEntrega.Atrasada,  Descripcion = "Entrega inicial con muchos errores", PuntajeRegistrado = 30, IntentosAlMomento = 0 });
            e10.Historial.Add(new HistorialEntrega { Id = 4, EntregaId = e10.Id, Fecha = hoy.AddDays(-10), EstadoAnterior = EstadoEntrega.Atrasada,   EstadoNuevo = EstadoEntrega.Reenviada, Descripcion = "Primer reenvío",                    PuntajeRegistrado = 50, IntentosAlMomento = 1 });
            e10.Historial.Add(new HistorialEntrega { Id = 5, EntregaId = e10.Id, Fecha = hoy.AddDays(-8),  EstadoAnterior = EstadoEntrega.Reenviada,  EstadoNuevo = EstadoEntrega.Reenviada, Descripcion = "Segundo reenvío con mejoras",       PuntajeRegistrado = 65, IntentosAlMomento = 2 });
            entregas.Add(e10);

            // Fabian – sin entregas (caso de riesgo)
            return entregas;
        }

        private static Entrega Crear(int id, int tareaId, int estudianteId,
            DateTime fechaEntrega, double puntaje, EstadoEntrega estado, int intentos) =>
            new Entrega
            {
                Id               = id,
                TareaId          = tareaId,
                EstudianteId     = estudianteId,
                FechaEntrega     = fechaEntrega,
                PuntajeObtenido  = puntaje,
                NotaFinal        = puntaje,
                Estado           = estado,
                Intentos         = intentos,
                Historial        = new List<HistorialEntrega>()
            };

        // ─── OPERACIONES CRUD ────────────────────────────────────────────────────

        public List<Entrega> ObtenerTodas() => _entregas;

        public Entrega? ObtenerPorId(int id) =>
            _entregas.FirstOrDefault(e => e.Id == id);

        public List<Entrega> ObtenerPorEstudiante(int estudianteId) =>
            _entregas.Where(e => e.EstudianteId == estudianteId).ToList();

        public List<Entrega> ObtenerPorTarea(int tareaId) =>
            _entregas.Where(e => e.TareaId == tareaId).ToList();

        public Entrega CrearEntrega(int tareaId, int estudianteId, double puntaje)
        {
            var tarea = _cursoTareaSystem.ObtenerTareaPorId(tareaId)
                ?? throw new InvalidOperationException($"Tarea {tareaId} no existe.");

            bool yaExiste = _entregas.Any(e => e.TareaId == tareaId && e.EstudianteId == estudianteId);
            if (yaExiste)
                throw new InvalidOperationException("El estudiante ya tiene una entrega registrada para esta tarea.");

            var ahora      = DateTime.Now;
            var diasAtraso = CalcularDiasAtraso(tarea.FechaLimite, ahora);
            var estado     = diasAtraso > 0 ? EstadoEntrega.Atrasada : EstadoEntrega.Entregada;
            var puntosPen  = CalcularPuntosPenalizacion(diasAtraso);
            var notaFinal  = Math.Max(PuntajeMinimo, puntaje - puntosPen);

            var nueva = new Entrega
            {
                Id              = _entregas.Count == 0 ? 1 : _entregas.Max(e => e.Id) + 1,
                TareaId         = tareaId,
                EstudianteId    = estudianteId,
                FechaEntrega    = ahora,
                PuntajeObtenido = puntaje,
                NotaFinal       = notaFinal,
                Estado          = estado,
                Intentos        = 0,
                Historial       = new List<HistorialEntrega>()
            };

            RegistrarHistorial(nueva, EstadoEntrega.Pendiente, estado,
                $"Entrega inicial. Días de atraso: {diasAtraso}", puntaje);

            _entregas.Add(nueva);
            return nueva;
        }

        // ─── MÓDULO 1: CÁLCULO DE NOTA CON PENALIZACIÓN ──────────────────────────

        public int CalcularDiasAtraso(DateTime fechaLimite, DateTime fechaEntrega)
        {
            int dias = (int)(fechaEntrega.Date - fechaLimite.Date).TotalDays;
            return dias > 0 ? dias : 0;
        }

        public double CalcularPuntosPenalizacion(int diasAtraso) =>
            diasAtraso switch
            {
                0    => 0.0,
                <= 3 => PenalizacionRango1,
                <= 6 => PenalizacionRango2,
                _    => PenalizacionRango3
            };

        public NotaResultado? CalcularNotaFinal(int entregaId)
        {
            var entrega = _entregas.FirstOrDefault(e => e.Id == entregaId);
            if (entrega is null) return null;

            var tarea = _cursoTareaSystem.ObtenerTareaPorId(entrega.TareaId);
            if (tarea is null) return null;

            int    diasAtraso         = CalcularDiasAtraso(tarea.FechaLimite, entrega.FechaEntrega);
            double puntosPenalizacion = CalcularPuntosPenalizacion(diasAtraso);

            return new NotaResultado
            {
                EntregaId           = entregaId,
                EstudianteId        = entrega.EstudianteId,
                TareaId             = entrega.TareaId,
                TituloTarea         = tarea.Titulo,
                NotaOriginal        = entrega.PuntajeObtenido,
                DiasAtraso          = diasAtraso,
                PuntosPenalizacion  = puntosPenalizacion,
                NotaFinal           = Math.Round(entrega.NotaFinal, 2),
                FueEntregadoATiempo = diasAtraso == 0,
                Estado              = entrega.Estado
            };
        }

        // ─── MÓDULO 1: TRANSICIONES DE ESTADO ────────────────────────────────────

        public (bool exito, string mensaje) CambiarEstado(int entregaId, EstadoEntrega nuevoEstado)
        {
            var entrega = _entregas.FirstOrDefault(e => e.Id == entregaId);
            if (entrega is null) return (false, "Entrega no encontrada.");

            bool esValida = EsTransicionValida(entrega.Estado, nuevoEstado);
            if (!esValida)
                return (false, $"Transición inválida: {entrega.Estado} → {nuevoEstado}. Operación no permitida.");

            var estadoAnterior = entrega.Estado;
            entrega.Estado     = nuevoEstado;

            RegistrarHistorial(entrega, estadoAnterior, nuevoEstado,
                $"Cambio manual de estado a '{nuevoEstado}'", entrega.PuntajeObtenido);

            return (true, $"Estado actualizado: {estadoAnterior} → {nuevoEstado}");
        }

        private static bool EsTransicionValida(EstadoEntrega actual, EstadoEntrega nuevo) =>
            (actual, nuevo) switch
            {
                (EstadoEntrega.Pendiente, EstadoEntrega.Entregada) => true,
                (EstadoEntrega.Pendiente, EstadoEntrega.Atrasada)  => true,
                (EstadoEntrega.Entregada, EstadoEntrega.Aprobada)  => true,
                (EstadoEntrega.Entregada, EstadoEntrega.Rechazada) => true,
                (EstadoEntrega.Atrasada,  EstadoEntrega.Aprobada)  => true,
                (EstadoEntrega.Atrasada,  EstadoEntrega.Rechazada) => true,
                _                                                  => false
            };

        private static void RegistrarHistorial(Entrega entrega,
            EstadoEntrega anterior, EstadoEntrega nuevo,
            string descripcion, double puntaje)
        {
            int nextId = entrega.Historial.Count == 0
                ? 1
                : entrega.Historial.Max(h => h.Id) + 1;

            entrega.Historial.Add(new HistorialEntrega
            {
                Id                = nextId,
                EntregaId         = entrega.Id,
                Fecha             = DateTime.Now,
                EstadoAnterior    = anterior,
                EstadoNuevo       = nuevo,
                Descripcion       = descripcion,
                PuntajeRegistrado = puntaje,
                IntentosAlMomento = entrega.Intentos
            });
        }

        public IEnumerable<Entrega> FiltrarEntregas(int? estudianteId, int? cursoId, EstadoEntrega? estado)
        {
            var query = _entregas.AsEnumerable();

            // Filtrar entregas del estudiante
            if (estudianteId.HasValue && estudianteId.Value > 0)
            {
                query = query.Where(e => e.EstudianteId == estudianteId.Value);
            }
            else
            {
                // Solo incluir estudiantes que sigan existiendo (activos)
                var estudiantesActivos = _estudianteSystem.ObtenerTodos().Select(est => est.Id).ToList();
                query = query.Where(e => estudiantesActivos.Contains(e.EstudianteId));
            }

            // Cruzar con las tareas del curso
            var todasLasTareas = _cursoTareaSystem.ObtenerTodasTareas();
            var tareasAFiltrar = todasLasTareas.ToList();

            if (cursoId.HasValue && cursoId.Value > 0)
            {
                tareasAFiltrar = _cursoTareaSystem.ObtenerTareasPorCurso(cursoId.Value).ToList();
                var idsTareas = tareasAFiltrar.Select(t => t.Id).ToList();
                query = query.Where(e => idsTareas.Contains(e.TareaId));
            }

            if (estado.HasValue)
            {
                query = query.Where(e => e.Estado == estado.Value);
            }

            // Procesamiento: Recalcular la nota final dinámicamente con las reglas de penalización actuales
            // para asegurar que los datos estén actualizados al consultarlos.
            var listaResultante = query.ToList();
            foreach (var entrega in listaResultante)
            {
                var tarea = tareasAFiltrar.FirstOrDefault(t => t.Id == entrega.TareaId);
                if (tarea != null)
                {
                    int diasAtraso = CalcularDiasAtraso(tarea.FechaLimite, entrega.FechaEntrega);
                    double penalizacion = CalcularPuntosPenalizacion(diasAtraso);
                    
                    // Aplicar penalización extra si hay reenvíos
                    if (entrega.Intentos > 0)
                    {
                        penalizacion += (entrega.Intentos * 2.0); // 2 puntos menos por cada reenvío extra
                    }

                    entrega.NotaFinal = Math.Max(0, entrega.PuntajeObtenido - penalizacion);
                }
            }

            // Ordenar por nota final descendente (Comparación objetiva)
            return listaResultante.OrderByDescending(e => e.NotaFinal);
        }
    }

    // ─── DTO RESULTADO DE NOTA ────────────────────────────────────────────────────
    public class NotaResultado
    {
        public int          EntregaId           { get; set; }
        public int          EstudianteId        { get; set; }
        public int          TareaId             { get; set; }
        public string       TituloTarea         { get; set; } = string.Empty;
        public double       NotaOriginal        { get; set; }
        public int          DiasAtraso          { get; set; }
        public double       PuntosPenalizacion  { get; set; }
        public double       NotaFinal           { get; set; }
        public bool         FueEntregadoATiempo { get; set; }
        public EstadoEntrega Estado             { get; set; }
    }
}
