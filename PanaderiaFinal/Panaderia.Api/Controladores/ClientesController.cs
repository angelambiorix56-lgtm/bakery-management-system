// CRUD de clientes:  GET api/clientes?texto=, GET api/clientes/{id}, POST, PUT {id}, DELETE {id}
[ApiController]
[Route("api/clientes")]
public class ClientesController : ControladorBase
{
    private ClienteServicio servicio;

    public ClientesController(ClienteServicio servicio)
    {
        this.servicio = servicio;
    }

    [HttpGet]
    public IActionResult Listar([FromQuery] string? texto)
    {
        return Ejecutar(() =>
        {
            if (!string.IsNullOrWhiteSpace(texto))
            {
                return servicio.Listar(texto);
            }
            return servicio.Listar();
        });
    }

    [HttpGet("{id:int}")]
    public IActionResult Obtener(int id)
    {
        return Ejecutar(() => servicio.Obtener(id));
    }

    [HttpPost]
    public IActionResult Crear([FromBody] ClienteDto dto)
    {
        return Ejecutar(() => servicio.Crear(dto));
    }

    [HttpPut("{id:int}")]
    public IActionResult Actualizar(int id, [FromBody] ClienteDto dto)
    {
        return Ejecutar(() => servicio.Actualizar(id, dto));
    }

    [HttpDelete("{id:int}")]
    public IActionResult Eliminar(int id)
    {
        return Ejecutar(() =>
        {
            servicio.Eliminar(id);
            return Mensaje("Cliente eliminado.");
        });
    }
}
