using Microsoft.AspNetCore.Mvc;
using TurnosProyeccion.Servicios;

namespace TuProyectoAPI.Controladores
{
    [ApiController] // Indica que esta clase responde a peticiones web (API REST)
    [Route("api/[controller]")] // La ruta será: tusitio.com/api/turnos
    public class TurnosController : ControllerBase
    {
        private readonly IServicioGeneradorTurnos _servicioGenerador;

        // Inyección de dependencias: ASP.NET nos da el servicio automáticamente
        public TurnosController(IServicioGeneradorTurnos servicioGenerador)
        {
            _servicioGenerador = servicioGenerador;
        }

        // POST: api/turnos/generar
        [HttpPost("generar")]
        public async Task<IActionResult> GenerarTurnos([FromBody] PeticionGenerarTurnos peticion)
        {
            try
            {
                await _servicioGenerador.GenerarTurnosAsync(peticion.FechaInicio, peticion.FechaFin);
                return Ok(new { mensaje = $"Turnos generados exitosamente desde {peticion.FechaInicio:dd/MM/yyyy} hasta {peticion.FechaFin:dd/MM/yyyy}." });
            }
            catch (Exception ex)
            {
                // En un entorno real, aquí usaríamos un ILogger para registrar el error
                return StatusCode(500, new { error = "Ocurrió un error al generar los turnos.", detalle = ex.Message });
            }
        }
    }

    // Un DTO (Data Transfer Object) simple para recibir las fechas en formato JSON
    public class PeticionGenerarTurnos
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
}