namespace PrograIII.API.Models;

public enum EstadoEntrega
{
    Pendiente = 0,
    Entregada = 1,
    Atrasada = 2,
    Rechazada = 3,
    Corregida = 4,
    Reenviada = 5,
    Aprobada = 6
}

public enum NivelRiesgo
{
    Seguro = 0,
    Advertencia = 1,
    EnRiesgo = 2
}
