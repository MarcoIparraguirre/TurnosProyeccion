using Microsoft.EntityFrameworkCore;
using TurnosProyeccion.Datos;
using TurnosProyeccion.Servicios;
using TurnosProyeccion.Workers;

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar el Contexto de Base de Datos (Entity Framework Core)
builder.Services.AddDbContext<TurnosDbContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("ConexionPorDefecto")));

// 2. Registrar nuestros Servicios y Workers
builder.Services.AddScoped<IServicioGeneradorTurnos, ServicioGeneradorTurnos>();
builder.Services.AddHostedService<WorkerNotificaciones>();

// 3. Configurar Controladores y Swagger (interfaz visual)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configurar el pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Esto activará la página web visual para probar la API
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers(); // Mapea las rutas hacia nuestro TurnosController

app.Run();