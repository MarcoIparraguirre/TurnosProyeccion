using Microsoft.EntityFrameworkCore;
using TurnosProyeccion.Modelos;

namespace TurnosProyeccion.Datos
{
    public class TurnosDbContext : DbContext
    {
        public TurnosDbContext(DbContextOptions<TurnosDbContext> options) : base(options)
        {
        }

        public DbSet<Persona> Personas { get; set; }
        public DbSet<HorarioReunion> HorariosReunion { get; set; }
        public DbSet<ParticipanteHorario> ParticipantesHorario { get; set; }
        public DbSet<TurnoReunion> TurnosReunion { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Persona>(entidad =>
            {
                entidad.HasKey(e => e.Id);
                entidad.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entidad.Property(e => e.CorreoElectronico).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<HorarioReunion>(entidad =>
            {
                entidad.HasKey(e => e.Id);
                entidad.Property(e => e.Descripcion).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<ParticipanteHorario>(entidad =>
            {
                entidad.HasKey(e => new { e.HorarioReunionId, e.PersonaId });

                entidad.HasOne(e => e.HorarioReunion)
                       .WithMany(h => h.Participantes)
                       .HasForeignKey(e => e.HorarioReunionId)
                       .OnDelete(DeleteBehavior.Cascade);

                entidad.HasOne(e => e.Persona)
                       .WithMany()
                       .HasForeignKey(e => e.PersonaId)
                       .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TurnoReunion>(entidad =>
            {
                entidad.HasKey(e => e.Id);

                entidad.HasOne(e => e.HorarioReunion)
                       .WithMany()
                       .HasForeignKey(e => e.HorarioReunionId)
                       .OnDelete(DeleteBehavior.Cascade);

                entidad.HasOne(e => e.Persona)
                       .WithMany()
                       .HasForeignKey(e => e.PersonaId)
                       .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
