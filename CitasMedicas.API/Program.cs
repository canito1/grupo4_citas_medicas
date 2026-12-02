using CitasMedicas.API.Interfaces;
using CitasMedicas.API.Middleware;
using CitasMedicas.API.Services;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ─── Servicios ───────────────────────────────────────────────────────────────

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serializar enums como strings (ej. "Programada" en vez de 0)
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        // Ignorar referencias circulares
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// Registrar servicios como Singleton para mantener los datos en memoria durante la ejecución
builder.Services.AddSingleton<IPacienteService, PacienteService>();
builder.Services.AddSingleton<IMedicoService, MedicoService>();
builder.Services.AddSingleton<ICitaService, CitaService>();

// OpenAPI
builder.Services.AddOpenApiDocument(options =>
{
    options.Title = "Citas Médicas API";
    options.Version = "v1";
    options.Description = "API RESTful para la gestión de citas médicas de una clínica privada. " +
                          "Permite registrar, consultar, actualizar y cancelar citas, pacientes y médicos.";
    options.PostProcess = document =>
    {
        document.Info.Contact = new NSwag.OpenApiContact
        {
            Name = "Equipo de Desarrollo Backend",
            Email = "dev@clinica.com"
        };
    };
});

var app = builder.Build();

// ─── Pipeline HTTP ────────────────────────────────────────────────────────────

// Middleware de manejo centralizado de excepciones (debe ir primero)
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi(options =>
    {
        options.Path = "/openapi/{documentName}.json";
    });
    app.MapScalarApiReference("/", options => options
        .WithTitle("Citas Médicas API")
        .WithOpenApiRoutePattern("/openapi/{documentName}.json"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
