namespace TurnosProyeccion.Modelos
{
    public class HorarioReunion
    {
        public int Id { get; set; }
        public DayOfWeek DiaSemana { get; set; } // Mantenemos DayOfWeek porque es nativo de .NET
        public TimeSpan Hora { get; set; }
        public string Descripcion { get; set; } = string.Empty;

        public ICollection<ParticipanteHorario> Participantes { get; set; } = new List<ParticipanteHorario>();
    }
}
