namespace PrograIIISolucion.Data.Models;

public class HistorialEntrega
{
    public int          Id                { get; set; }
    public int          EntregaId         { get; set; }
    public DateTime     Fecha             { get; set; }
    public EstadoEntrega EstadoAnterior   { get; set; }
    public EstadoEntrega EstadoNuevo      { get; set; }
    public string       Descripcion       { get; set; } = string.Empty;
    public double       PuntajeRegistrado { get; set; }
    public int          IntentosAlMomento { get; set; }
}

public class Entrega
{
    public int    Id              { get; set; }
    public int    TareaId         { get; set; }
    public int    EstudianteId    { get; set; }
    public DateTime FechaEntrega  { get; set; }
    public double PuntajeObtenido { get; set; }
    public double NotaFinal       { get; set; }
    public EstadoEntrega Estado   { get; set; } = EstadoEntrega.Pendiente;
    public int    Intentos        { get; set; } = 0;
    public List<HistorialEntrega> Historial { get; set; } = new();
}
