// Ventas:
//   GET  api/ventas                         -> historial
//   GET  api/ventas?desde=2026-12-01&hasta=2026-12-31 -> historial por fechas
//   GET  api/ventas/{id}                    -> una venta con sus líneas
//   POST api/ventas/cotizar                 -> calcula totales sin guardar
//   POST api/ventas                         -> registra la venta (descuenta el stock)
[ApiController]
[Route("api/ventas")]
public class VentasController : ControladorBase
{
    private VentaServicio servicio;

    public VentasController(VentaServicio servicio)
    {
        this.servicio = servicio;
    }

    [HttpGet]
    public IActionResult Listar([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
    {
        return Ejecutar(() =>
        {
            if (desde.HasValue && hasta.HasValue)
            {
                return servicio.Listar(desde.Value, hasta.Value);
            }
            return servicio.Listar();
        });
    }

    [HttpGet("{id:int}")]
    public IActionResult Obtener(int id)
    {
        return Ejecutar(() => servicio.Obtener(id));
    }

    [HttpPost("cotizar")]
    public IActionResult Cotizar([FromBody] VentaDto dto)
    {
        return Ejecutar(() => servicio.Cotizar(dto));
    }

    [HttpPost]
    public IActionResult Registrar([FromBody] VentaDto dto)
    {
        return Ejecutar(() => servicio.Registrar(dto));
    }
}
