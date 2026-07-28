using PrograIII.API.Models;

namespace PrograIII.API.Services;

/// <summary>
/// Módulo 1: Lógica de cálculo de nota final con penalizaciones,
/// comparación de puntajes y manejo de estados de entrega.
/// </summary>
public class EntregaService
{
    // ─── CONSTANTES CONFIGURABLES ────────────────────────────────────
    public const double PenalizacionPorDia = 5.0;  // -5 puntos por día de atraso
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
            throw new InvalidOperationException("El estudiante ya tiene una entrega registrada para esta tarea. Use reenvío.");

        var ahora       = DateTime.Now;
        var diasAtraso  = CalcularDiasAtraso(tarea.FechaLimite, ahora);
        var estado      = diasAtraso > 0 ? EstadoEntrega.Atrasada : EstadoEntrega.Entregada;

        var nueva = new Entrega
        {
            Id              = _entregas.Count == 0 ? 1 : _entregas.Max(e => e.Id) + 1,
            TareaId         = tareaId,
            EstudianteId    = estudianteId,
            FechaEntrega    = ahora,
            PuntajeObtenido = puntaje,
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
    /// Calcula la penalización total en puntos según los días de atraso.
    /// Penalización = diasAtraso * 5 puntos/día (configurable).
    /// </summary>
    public double CalcularPenalizacion(int diasAtraso) =>
        diasAtraso * PenalizacionPorDia;

    /// <summary>
    /// Retorna el resumen completo de nota de una entrega:
    /// puntaje original, penalización y nota final.
    /// </summary>
    public NotaResultado? CalcularNotaFinal(int entregaId)
    {
        var entrega = _entregas.FirstOrDefault(e => e.Id == entregaId);
        if (entrega is null) return null;

        var tarea = _tareas.FirstOrDefault(t => t.Id == entrega.TareaId);
        if (tarea is null) return null;

        int    diasAtraso    = CalcularDiasAtraso(tarea.FechaLimite, entrega.FechaEntrega);
        double penalizacion  = CalcularPenalizacion(diasAtraso);
        double notaOriginal  = entrega.PuntajeObtenido;
        double notaFinal     = Math.Max(PuntajeMinimo, notaOriginal - penalizacion);

        return new NotaResultado
        {
            EntregaId      = entregaId,
            EstudianteId   = entrega.EstudianteId,
            TareaId        = entrega.TareaId,
            TituloTarea    = tarea.Titulo,
            NotaOriginal   = notaOriginal,
            DiasAtraso     = diasAtraso,
            PenalizacionAplicada = penalizacion,
            NotaFinal      = notaFinal,
            FueEntregadoATiempo = diasAtraso == 0,
            Estado         = entrega.Estado,
            Intentos       = entrega.Intentos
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
            (EstadoEntrega.Pendiente,  EstadoEntrega.Entregada) => true,
            (EstadoEntrega.Pendiente,  EstadoEntrega.Atrasada)  => true,
            (EstadoEntrega.Entregada,  EstadoEntrega.Aprobada)  => true,
            (EstadoEntrega.Entregada,  EstadoEntrega.Rechazada) => true,
            (EstadoEntrega.Atrasada,   EstadoEntrega.Aprobada)  => true,
            (EstadoEntrega.Atrasada,   EstadoEntrega.Rechazada) => true,
            (EstadoEntrega.Atrasada,   EstadoEntrega.Reenviada) => true,
            (EstadoEntrega.Rechazada,  EstadoEntrega.Reenviada) => true,
            (EstadoEntrega.Reenviada,  EstadoEntrega.Aprobada)  => true,
            (EstadoEntrega.Reenviada,  EstadoEntrega.Rechazada) => true,
            (EstadoEntrega.Reenviada,  EstadoEntrega.Corregida) => true,
            (EstadoEntrega.Corregida,  EstadoEntrega.Aprobada)  => true,
            _ => false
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
    public int    EntregaId            { get; set; }
    public int    EstudianteId         { get; set; }
    public int    TareaId              { get; set; }
    public string TituloTarea          { get; set; } = string.Empty;
    public double NotaOriginal         { get; set; }
    public int    DiasAtraso           { get; set; }
    public double PenalizacionAplicada { get; set; }
    public double NotaFinal            { get; set; }
    public bool   FueEntregadoATiempo  { get; set; }
    public EstadoEntrega Estado        { get; set; }
    public int    Intentos             { get; set; }
}
