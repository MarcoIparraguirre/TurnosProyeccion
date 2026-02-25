namespace TurnosProyeccion.Modelos
{
    public class TurnoReunion
    {
        public int Id { get; set; }
        public DateTime FechaTurno { get; set; }

        public int HorarioReunionId { get; set; }
        public HorarioReunion? HorarioReunion { get; set; }

        public int PersonaId { get; set; }
        public Persona? Persona { get; set; }

        public bool Notificado { get; set; } = false;
    }
}
