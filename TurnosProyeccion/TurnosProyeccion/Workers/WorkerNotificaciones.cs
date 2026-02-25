using Microsoft.EntityFrameworkCore;
using TurnosProyeccion.Datos;

namespace TurnosProyeccion.Workers
{
    public class WorkerNotificaciones : BackgroundService
    {
        private readonly IServiceProvider _proveedorServicios;
        private readonly ILogger<WorkerNotificaciones> _logger;

        public WorkerNotificaciones(IServiceProvider proveedorServicios, ILogger<WorkerNotificaciones> logger)
        {
            _proveedorServicios = proveedorServicios;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Verificando turnos para notificar...");

                using (var scope = _proveedorServicios.CreateScope())
                {
                    var contexto = scope.ServiceProvider.GetRequiredService<TurnosDbContext>();

                    var fechaLimite = DateTime.Now.AddDays(3);
                    var turnosANotificar = await contexto.TurnosReunion
                        .Include(t => t.Persona)
                        .Include(t => t.HorarioReunion)
                        .Where(t => t.FechaTurno <= fechaLimite && t.FechaTurno > DateTime.Now && !t.Notificado)
                        .ToListAsync(stoppingToken);

                    foreach (var turno in turnosANotificar)
                    {
                        _logger.LogInformation($"Notificando a {turno.Persona?.Nombre} para el turno del {turno.FechaTurno}");

                        turno.Notificado = true;
                    }

                    await contexto.SaveChangesAsync(stoppingToken);
                }

                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }
    }
}
