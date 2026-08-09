namespace PrograIIISolucion.Data.Models;

public class Curso
{
    public int    Id          { get; set; }
    public string Nombre      { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int    CreditosMax  { get; set; }
    public int TotalTareasProyectadas { get; set; }
}
