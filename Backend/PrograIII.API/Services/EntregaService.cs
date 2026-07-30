using PrograIII.API.Models;

namespace PrograIII.API.Services;

/// <summary>
/// Módulo 1: Lógica de cálculo de nota final con penalizaciones por rango
/// de días de atraso y manejo de estados de entrega.
/// </summary>
public class EntregaService
{
    // ─── CONSTANTES DE PENALIZACIÓN POR RANGO ────────────────────────
    /// <summary>Rebajo de 5 puntos si el atraso es entre 1 y 3 días.</summary>
    public const double PenalizacionRango1 = 5.0;
    /// <summary>Rebajo de 7.5 puntos si el atraso es entre 4 y 6 días.</summary>
    public const double PenalizacionRango2 = 7.5;
    /// <summary>Rebajo de 10 puntos si el atraso es de 7 o más días.</summary>
    public const double PenalizacionRango3 = 10.0;
    public const double PuntajeMinimo      = 0.0;

    // ─── LISTAS ESTÁTICAS (persistencia en memoria) ──────────────────
    private readonly List<Entrega> _entregas;
    private readonly List<Tarea>   _tareas;

    public EntregaService(List<Entrega> entregas, List<Tarea> tareas)
    {
        _entregas = entregas;
        _tareas   = tareas;
    }

    // ─── OPERACIONES CRUD BÁSICAS ────────────────────────────────────

    public List<Entrega> ObtenerTodas() => _entregas;

    public Entrega? ObtenerPorId(int id) =>
        _entregas.FirstOrDefault(e => e.Id == id);

    public List<Entrega> ObtenerPorEstudiante(int estudianteId) =>
        _entregas.Where(e => e.EstudianteId == estudianteId).ToList();

    public List<Entrega> ObtenerPorTarea(int tareaId) =>
        _entregas.Where(e => e.TareaId == tareaId).ToList();

    public Entrega CrearEntrega(int tareaId, int estudianteId, double puntaje)
    {
        var tarea = _tareas.FirstOrDefault(t => t.Id == tareaId)
            ?? throw new InvalidOperationException($"Tarea {tareaId} no existe.");

        bool yaExiste = _entregas.Any(e => e.TareaId == tareaId && e.EstudianteId == estudianteId);
        if (yaExiste)
            throw new InvalidOperationException("El estudiante ya tiene una entrega registrada para esta tarea.");

        var ahora       = DateTime.Now;
        var diasAtraso  = CalcularDiasAtraso(tarea.FechaLimite, ahora);
        var estado      = diasAtraso > 0 ? EstadoEntrega.Atrasada : EstadoEntrega.Entregada;
        var puntosPen   = CalcularPuntosPenalizacion(diasAtraso);
        var notaFinal   = Math.Max(PuntajeMinimo, puntaje - puntosPen);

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

        // Registrar en historial
        RegistrarHistorial(nueva, EstadoEntrega.Pendiente, estado,
            $"Entrega inicial. Días de atraso: {diasAtraso}", puntaje);

        _entregas.Add(nueva);
        return nueva;
    }

    // ─── MÓDULO 1: CÁLCULO DE NOTA CON PENALIZACIÓN ──────────────────

    /// <summary>
    /// Calcula los días de atraso entre la fecha límite y la fecha de entrega.
    /// Retorna 0 si fue a tiempo.
    /// </summary>
    public int CalcularDiasAtraso(DateTime fechaLimite, DateTime fechaEntrega)
    {
        int dias = (int)(fechaEntrega.Date - fechaLimite.Date).TotalDays;
        return dias > 0 ? dias : 0;
    }

    /// <summary>
    /// Determina los puntos de penalización según el rango de días de atraso:
    ///   0 días       → 0 pts (a tiempo)
    ///   1 – 3 días   → 5 pts
    ///   4 – 6 días   → 7.5 pts
    ///   7 o más días → 10 pts
    /// </summary>
    public double CalcularPuntosPenalizacion(int diasAtraso) =>
        diasAtraso switch
        {
            0         => 0.0,
            <= 3      => PenalizacionRango1,
            <= 6      => PenalizacionRango2,
            _         => PenalizacionRango3
        };

    /// <summary>
    /// Retorna el resumen completo de nota de una entrega:
    /// puntaje original, puntos de penalización aplicados y nota final.
    /// Nota final = notaOriginal - puntosPenalizacion.
    /// </summary>
    public NotaResultado? CalcularNotaFinal(int entregaId)
    {
        var entrega = _entregas.FirstOrDefault(e => e.Id == entregaId);
        if (entrega is null) return null;

        var tarea = _tareas.FirstOrDefault(t => t.Id == entrega.TareaId);
        if (tarea is null) return null;

        int    diasAtraso           = CalcularDiasAtraso(tarea.FechaLimite, entrega.FechaEntrega);
        double puntosPenalizacion   = CalcularPuntosPenalizacion(diasAtraso);

        return new NotaResultado
        {
            EntregaId             = entregaId,
            EstudianteId          = entrega.EstudianteId,
            TareaId               = entrega.TareaId,
            TituloTarea           = tarea.Titulo,
            NotaOriginal          = entrega.PuntajeObtenido,
            DiasAtraso            = diasAtraso,
            PuntosPenalizacion    = puntosPenalizacion,
            NotaFinal             = Math.Round(entrega.NotaFinal, 2),
            FueEntregadoATiempo   = diasAtraso == 0,
            Estado                = entrega.Estado
        };
    }

    // ─── MÓDULO 1: TRANSICIONES DE ESTADO ────────────────────────────

    /// <summary>
    /// Cambia el estado de una entrega respetando las transiciones válidas.
    /// No todas las combinaciones de estados son permitidas.
    /// </summary>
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

    /// <summary>
    /// Define las transiciones de estado permitidas en el sistema.
    /// </summary>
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

    // ─── HISTORIAL ────────────────────────────────────────────────────

    private static void RegistrarHistorial(Entrega entrega,
        EstadoEntrega anterior, EstadoEntrega nuevo,
        string descripcion, double puntaje)
    {
        int nextId = entrega.Historial.Count == 0
            ? 1
            : entrega.Historial.Max(h => h.Id) + 1;

        entrega.Historial.Add(new HistorialEntrega
        {
            Id                 = nextId,
            EntregaId          = entrega.Id,
            Fecha              = DateTime.Now,
            EstadoAnterior     = anterior,
            EstadoNuevo        = nuevo,
            Descripcion        = descripcion,
            PuntajeRegistrado  = puntaje,
            IntentosAlMomento  = entrega.Intentos
        });
    }
}

// ─── DTO RESULTADO DE NOTA ────────────────────────────────────────────
public class NotaResultado
{
    public int    EntregaId               { get; set; }
    public int    EstudianteId            { get; set; }
    public int    TareaId                 { get; set; }
    public string TituloTarea             { get; set; } = string.Empty;
    public double NotaOriginal            { get; set; }
    public int    DiasAtraso              { get; set; }
    public double PuntosPenalizacion      { get; set; }
    public double NotaFinal               { get; set; }
    public bool   FueEntregadoATiempo     { get; set; }
    public EstadoEntrega Estado           { get; set; }
}
