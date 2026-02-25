using Microsoft.EntityFrameworkCore;
using TurnosProyeccion.Datos;
using TurnosProyeccion.Modelos;

namespace TurnosProyeccion.Servicios
{
    public class ServicioGeneradorTurnos : IServicioGeneradorTurnos
    {
        private readonly TurnosDbContext _contexto;

        public ServicioGeneradorTurnos(TurnosDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task GenerarTurnosAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            var horarios = await _contexto.HorariosReunion
                .Include(h => h.Participantes.OrderBy(p => p.IndiceOrden))
                .ToListAsync();

            for (DateTime fecha = fechaInicio.Date; fecha <= fechaFin.Date; fecha = fecha.AddDays(1))
            {
                var horariosDelDia = horarios.Where(h => h.DiaSemana == fecha.DayOfWeek).ToList();

                foreach (var horario in horariosDelDia)
                {
                    if (!horario.Participantes.Any()) continue;

                    var ultimoTurno = await _contexto.TurnosReunion
                        .Where(t => t.HorarioReunionId == horario.Id)
                        .OrderByDescending(t => t.FechaTurno)
                        .FirstOrDefaultAsync();

                    int indiceSiguienteParticipante = 0;

                    if (ultimoTurno != null)
                    {
                        var ultimoParticipante = horario.Participantes
                            .FirstOrDefault(p => p.PersonaId == ultimoTurno.PersonaId);

                        if (ultimoParticipante != null)
                        {
                            var listaParticipantes = horario.Participantes.ToList();
                            int indiceActual = listaParticipantes.IndexOf(ultimoParticipante);

                            // Lógica Round-Robin
                            indiceSiguienteParticipante = (indiceActual + 1) % listaParticipantes.Count;
                        }
                    }

                    var idSiguientePersona = horario.Participantes.ElementAt(indiceSiguienteParticipante).PersonaId;

                    var nuevoTurno = new TurnoReunion
                    {
                        FechaTurno = fecha.Add(horario.Hora),
                        HorarioReunionId = horario.Id,
                        PersonaId = idSiguientePersona,
                        Notificado = false
                    };

                    _contexto.TurnosReunion.Add(nuevoTurno);
                }
            }

            await _contexto.SaveChangesAsync();
        }
    }
}
