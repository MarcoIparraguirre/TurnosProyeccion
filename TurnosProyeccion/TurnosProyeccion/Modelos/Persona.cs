namespace TurnosProyeccion.Modelos
{
    public class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string CorreoElectronico { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}
