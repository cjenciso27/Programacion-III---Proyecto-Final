using PrograIII.API.Models;

namespace PrograIII.API.Services;

/// <summary>
/// Módulo 3: Control de reenvíos con validación de límites,
/// recálculo dinámico de penalización e historial de trazabilidad completo.
/// </summary>
public class ReenvioService
{
    // ─── CONSTANTES ───────────────────────────────────────────────────
    public const int    MaxReenvios             = 2;    // Máximo 2 reenvíos permitidos
    public const double PenalizacionBaseAtraso  = 5.0;  // -5 pts/día (igual que EntregaService)
    public const double PenalizacionPorReenvio  = 3.0;  // -3 pts adicionales por cada reenvío previo

    private readonly List<Entrega>    _entregas;
    private readonly List<Tarea>      _tareas;
    private readonly List<Estudiante> _estudiantes;

    public ReenvioService(
        List<Entrega>    entregas,
        List<Tarea>      tareas,
        List<Estudiante> estudiantes)
    {
        _entregas    = entregas;
        _tareas      = tareas;
        _estudiantes = estudiantes;
    }

    // ─── MÓDULO 3A: VALIDACIÓN DE REENVÍO ────────────────────────────

    /// <summary>
    /// Determina si un estudiante puede reenviar una tarea determinada.
    /// Reglas:
    ///   1. Debe existir una entrega previa.
    ///   2. El número de intentos previos no debe superar el máximo.
    ///   3. El estado actual debe permitir reenvío (no Aprobada).
    /// </summary>
    public ValidacionReenvio PuedeReenviar(int estudianteId, int tareaId)
    {
        var entrega = _entregas.FirstOrDefault(
            e => e.EstudianteId == estudianteId && e.TareaId == tareaId);

        if (entrega is null)
            return new ValidacionReenvio
            {
                Puede   = false,
                Motivo  = "No existe una entrega previa para esta tarea. Debe entregar primero.",
                IntentosUsados   = 0,
                IntentosRestantes = MaxReenvios
            };

        if (entrega.Estado == EstadoEntrega.Aprobada)
            return new ValidacionReenvio
            {
                Puede   = false,
                Motivo  = "La entrega ya fue aprobada. No se puede reenviar.",
                IntentosUsados    = entrega.Intentos,
                IntentosRestantes = 0
            };

        if (entrega.Intentos >= MaxReenvios)
            return new ValidacionReenvio
            {
                Puede   = false,
                Motivo  = $"Se alcanzó el límite máximo de {MaxReenvios} reenvíos permitidos.",
                IntentosUsados    = entrega.Intentos,
                IntentosRestantes = 0
            };

        int restantes = MaxReenvios - entrega.Intentos;

        // Calcular penalización estimada para el reenvío
        var tarea       = _tareas.FirstOrDefault(t => t.Id == tareaId);
        var preview     = tarea is not null
            ? CalcularPenalizacionReenvio(entrega.Intentos + 1, DateTime.Now, tarea.FechaLimite)
            : 0;

        return new ValidacionReenvio
        {
            Puede             = true,
            Motivo            = $"Reenvío permitido. Intento #{entrega.Intentos + 1} de {MaxReenvios}.",
            IntentosUsados    = entrega.Intentos,
            IntentosRestantes = restantes,
            PenalizacionEstimada = preview
        };
    }

    // ─── MÓDULO 3B: EJECUTAR REENVÍO ─────────────────────────────────

    /// <summary>
    /// Registra un reenvío:
    ///   - Valida que sea permitido.
    ///   - Actualiza el puntaje y estado.
    ///   - Recalcula la penalización dinámica según intentos + días de atraso.
    ///   - Registra en el historial (trazabilidad).
    /// </summary>
    public ResultadoReenvio Reenviar(int estudianteId, int tareaId, double nuevoPuntaje)
    {
        var validacion = PuedeReenviar(estudianteId, tareaId);
        if (!validacion.Puede)
            throw new InvalidOperationException(validacion.Motivo);

        var entrega = _entregas.First(
            e => e.EstudianteId == estudianteId && e.TareaId == tareaId);
        var tarea   = _tareas.First(t => t.Id == tareaId);

        // Calcular penalización dinámica para este reenvío
        int    intentoActual = entrega.Intentos + 1;
        double penalizacion  = CalcularPenalizacionReenvio(intentoActual, DateTime.Now, tarea.FechaLimite);
        double notaFinal     = Math.Max(0, nuevoPuntaje - penalizacion);

        // Guardar estado anterior para el historial
        var estadoAnterior = entrega.Estado;

        // Actualizar entrega
        entrega.PuntajeObtenido = nuevoPuntaje;
        entrega.FechaEntrega    = DateTime.Now;
        entrega.Estado          = EstadoEntrega.Reenviada;
        entrega.Intentos        = intentoActual;

        // Registrar en historial
        int nextHistId = entrega.Historial.Count == 0
            ? 1 : entrega.Historial.Max(h => h.Id) + 1;

        entrega.Historial.Add(new HistorialEntrega
        {
            Id                = nextHistId,
            EntregaId         = entrega.Id,
            Fecha             = DateTime.Now,
            EstadoAnterior    = estadoAnterior,
            EstadoNuevo       = EstadoEntrega.Reenviada,
            Descripcion       = $"Reenvío #{intentoActual}: Puntaje={nuevoPuntaje}, Penalización={penalizacion}, NotaFinal={notaFinal}",
            PuntajeRegistrado = nuevoPuntaje,
            IntentosAlMomento = intentoActual
        });

        return new ResultadoReenvio
        {
            EntregaId            = entrega.Id,
            EstudianteId         = estudianteId,
            TareaId              = tareaId,
            TituloTarea          = tarea.Titulo,
            NumerodeIntento      = intentoActual,
            NuevoPuntaje         = nuevoPuntaje,
            PenalizacionAplicada = penalizacion,
            NotaFinal            = notaFinal,
            EstadoResultante     = entrega.Estado,
            IntentosRestantes    = MaxReenvios - intentoActual,
            FechaReenvio         = entrega.FechaEntrega
        };
    }

    // ─── MÓDULO 3C: HISTORIAL / TRAZABILIDAD ─────────────────────────

    /// <summary>
    /// Retorna el historial completo de una entrega con toda la trazabilidad.
    /// </summary>
    public HistorialCompleto? ObtenerHistorial(int estudianteId, int tareaId)
    {
        var entrega    = _entregas.FirstOrDefault(
            e => e.EstudianteId == estudianteId && e.TareaId == tareaId);
        var tarea      = _tareas.FirstOrDefault(t => t.Id == tareaId);
        var estudiante = _estudiantes.FirstOrDefault(e => e.Id == estudianteId);

        if (entrega is null || tarea is null || estudiante is null) return null;

        return new HistorialCompleto
        {
            EntregaId        = entrega.Id,
            EstudianteId     = estudianteId,
            NombreEstudiante = estudiante.Nombre,
            TareaId          = tareaId,
            TituloTarea      = tarea.Titulo,
            EstadoActual     = entrega.Estado,
            PuntajeActual    = entrega.PuntajeObtenido,
            TotalIntentos    = entrega.Intentos,
            IntentosRestantes = Math.Max(0, MaxReenvios - entrega.Intentos),
            Eventos          = entrega.Historial
                .OrderBy(h => h.Fecha)
                .ToList()
        };
    }

    // ─── CÁLCULO DINÁMICO DE PENALIZACIÓN POR REENVÍO ────────────────

    /// <summary>
    /// Penalización dinámica = (días de atraso × 5) + (intentos previos × 3).
    /// Incrementa con cada reenvío para desincentivar atrasos repetidos.
    /// </summary>
    public double CalcularPenalizacionReenvio(int intentoActual, DateTime fechaEntrega, DateTime fechaLimite)
    {
        int diasAtraso       = Math.Max(0, (int)(fechaEntrega.Date - fechaLimite.Date).TotalDays);
        double penDiasAtraso = diasAtraso * PenalizacionBaseAtraso;
        double penIntentos   = (intentoActual - 1) * PenalizacionPorReenvio; // intentos previos
        return penDiasAtraso + penIntentos;
    }
}

// ─── DTOs ─────────────────────────────────────────────────────────────
public class ValidacionReenvio
{
    public bool   Puede               { get; set; }
    public string Motivo              { get; set; } = string.Empty;
    public int    IntentosUsados      { get; set; }
    public int    IntentosRestantes   { get; set; }
    public double PenalizacionEstimada { get; set; }
}

public class ResultadoReenvio
{
    public int    EntregaId            { get; set; }
    public int    EstudianteId         { get; set; }
    public int    TareaId              { get; set; }
    public string TituloTarea          { get; set; } = string.Empty;
    public int    NumerodeIntento      { get; set; }
    public double NuevoPuntaje         { get; set; }
    public double PenalizacionAplicada { get; set; }
    public double NotaFinal            { get; set; }
    public EstadoEntrega EstadoResultante { get; set; }
    public int    IntentosRestantes    { get; set; }
    public DateTime FechaReenvio       { get; set; }
}

public class HistorialCompleto
{
    public int    EntregaId         { get; set; }
    public int    EstudianteId      { get; set; }
    public string NombreEstudiante  { get; set; } = string.Empty;
    public int    TareaId           { get; set; }
    public string TituloTarea       { get; set; } = string.Empty;
    public EstadoEntrega EstadoActual { get; set; }
    public double PuntajeActual     { get; set; }
    public int    TotalIntentos     { get; set; }
    public int    IntentosRestantes { get; set; }
    public List<HistorialEntrega> Eventos { get; set; } = new();
}
