namespace TurnosProyeccion.Modelos
{
    public class ParticipanteHorario
    {
        public int HorarioReunionId { get; set; }
        public HorarioReunion? HorarioReunion { get; set; }

        public int PersonaId { get; set; }
        public Persona? Persona { get; set; }

        public int IndiceOrden { get; set; } // Define quién va primero, segundo, etc.
    }
}
