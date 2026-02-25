namespace TurnosProyeccion.Servicios
{
    public interface IServicioGeneradorTurnos
    {
        Task GenerarTurnosAsync(DateTime fechaInicio, DateTime fechaFin);
    }
}
