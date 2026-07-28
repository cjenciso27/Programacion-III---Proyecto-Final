using PrograIII.API.Data;
using PrograIII.API.Models;
using PrograIII.API.Services;

var builder = WebApplication.CreateBuilder(args);

// ─── LISTAS ESTÁTICAS (persistencia en memoria) ───────────────────────
// Se registran como singletons para que todos los servicios compartan los mismos datos.
var estudiantes = new List<Estudiante>();
var cursos      = new List<Curso>();
var tareas      = new List<Tarea>();
var entregas    = new List<Entrega>();

// Inicializar datos de prueba (mock data)
DataSeeder.Seed(estudiantes, cursos, tareas, entregas);

builder.Services.AddSingleton(estudiantes);
builder.Services.AddSingleton(cursos);
builder.Services.AddSingleton(tareas);
builder.Services.AddSingleton(entregas);

// ─── SERVICIOS ────────────────────────────────────────────────────────
builder.Services.AddSingleton<EstudianteService>();
builder.Services.AddSingleton<CursoService>();
builder.Services.AddSingleton<TareaService>();
builder.Services.AddSingleton<EntregaService>();
builder.Services.AddSingleton<CumplimientoService>();
builder.Services.AddSingleton<ReenvioService>();

// ─── CORS (para que React pueda consumir la API) ──────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        // Serializar enums como string (ej: "Aprobada" en vez de 6)
        opts.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "PrograIII API – Sistema de Gestión Académica",
        Version     = "v1",
        Description = "API REST para gestión de estudiantes, cursos, tareas y entregas. " +
                      "Incluye módulos de cálculo de notas, cumplimiento académico y control de reenvíos. " +
                      "Grupo 2 – Programación III, UIA."
    });
});

// ─── PIPELINE ─────────────────────────────────────────────────────────
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PrograIII API v1");
    c.RoutePrefix = string.Empty; // Swagger en la raíz: http://localhost:xxxx/
});

app.UseCors("ReactPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();
