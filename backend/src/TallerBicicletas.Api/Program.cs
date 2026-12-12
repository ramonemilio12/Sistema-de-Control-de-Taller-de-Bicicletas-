using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using TallerBicicletas.Api.Middleware;
using TallerBicicletas.Application;
using TallerBicicletas.Infrastructure;
using TallerBicicletas.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// La cadena de conexión se lee de la configuración. En producción/despliegue se
// sobrescribe con la variable de entorno ConnectionStrings__DefaultConnection,
// de modo que no se guardan credenciales en el repositorio (RNF-07).
var cadenaConexion = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se configuró la cadena de conexión 'DefaultConnection'. " +
        "Defínala con la variable de entorno ConnectionStrings__DefaultConnection.");

// Registro de las capas de infraestructura y aplicación.
builder.Services.AddInfrastructure(cadenaConexion);
builder.Services.AddApplication();

// Controladores con los enums serializados como texto (por ejemplo, "Entregada").
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Validación de modelos con un JSON uniforme (RNF-04).
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errores = context.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .ToArray();

        return new BadRequestObjectResult(new
        {
            exito = false,
            mensaje = "Datos inválidos.",
            errores
        });
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Sistema de Control de Taller de Bicicletas",
        Version = "v1",
        Description = "API REST para la gestión de clientes, bicicletas, técnicos y órdenes de reparación."
    });
});

// CORS abierto para la aplicación de frontend (v1 sin autenticación).
const string politicaCors = "Frontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(politicaCors, policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// Se aplican las migraciones y se cargan los datos de prueba al iniciar.
using (var scope = app.Services.CreateScope())
{
    try
    {
        var contexto = scope.ServiceProvider.GetRequiredService<TallerBicicletasDbContext>();
        await TallerDbInitializer.SeedAsync(contexto);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex,
            "No se pudo inicializar la base de datos. Verifique que SQL Server esté " +
            "disponible y que la cadena de conexión sea correcta.");
    }
}

// Manejo centralizado de errores (RNF-04): siempre primero en la tubería.
app.UseMiddleware<ManejadorErroresMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Taller de Bicicletas API v1");
});

app.UseCors(politicaCors);

app.MapControllers();

app.Run();
