namespace PrograIIISolucion.Data.Models;

public class Tarea
{
    public int    Id              { get; set; }
    public int    CursoId        { get; set; }
    public string Titulo         { get; set; } = string.Empty;
    public string Descripcion    { get; set; } = string.Empty;
    public DateTime FechaLimite  { get; set; }
    public double PuntajeMaximo  { get; set; }
    public double PorcentajeCurso { get; set; } // Ej: 20 = 20% del curso
}
