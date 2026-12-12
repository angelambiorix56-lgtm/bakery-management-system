// =====================================================================
// Angel Liriano
// Proyecto final: Sistema de Gestión para Panadería
// CAPA DE SERVICIO (API REST): recibe las peticiones del cliente Windows Forms,
// las pasa a la capa de negocio y devuelve las respuestas en JSON.
// =====================================================================

WebApplicationBuilder constructor = WebApplication.CreateBuilder(args);

// La cadena de conexión se lee de appsettings.json (clave ConnectionStrings:PanaderiaDB).
string cadenaDeConexion = constructor.Configuration.GetConnectionString("PanaderiaDB") ?? "";

// Se registra cada clase UNA sola vez (singleton) y .NET se la entrega a quien la necesite.
// Esto se llama inyección de dependencias y mantiene las capas separadas.
constructor.Services.AddSingleton(new ConexionBD(cadenaDeConexion));
constructor.Services.AddSingleton<ProductoFabrica>();
constructor.Services.AddSingleton<Convertidor>();

// Capa de datos
constructor.Services.AddSingleton<CategoriaRepositorio>();
constructor.Services.AddSingleton<ClienteRepositorio>();
constructor.Services.AddSingleton<ProductoRepositorio>();
constructor.Services.AddSingleton<VentaRepositorio>();

// Capa de negocio
constructor.Services.AddSingleton<SaludServicio>();
constructor.Services.AddSingleton<CategoriaServicio>();
constructor.Services.AddSingleton<ClienteServicio>();
constructor.Services.AddSingleton<ProductoServicio>();
constructor.Services.AddSingleton<VentaServicio>();

// Los DTO usan textos vacíos como valor por defecto (por ejemplo, un cliente sin teléfono),
// así que se desactiva la regla que exigiría todo texto no nulo. Las validaciones reales las hace la capa de negocio.
constructor.Services.AddControllers(opciones =>
{
    opciones.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
})
.ConfigureApiBehaviorOptions(opciones =>
{
    // Si llega un JSON dañado, se responde con el mismo formato de error que usa el resto de la API.
    opciones.InvalidModelStateResponseFactory = contexto =>
    {
        ErrorDto error = new ErrorDto();
        error.Error = "Los datos enviados no son válidos.";
        return new BadRequestObjectResult(error);
    };
});

WebApplication aplicacion = constructor.Build();
aplicacion.MapGet("/", () => "API de la panadería en línea. Prueba /api/salud");
aplicacion.MapControllers();
aplicacion.Run();
