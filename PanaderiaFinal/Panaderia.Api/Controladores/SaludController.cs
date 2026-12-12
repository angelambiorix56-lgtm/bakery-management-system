// GET api/salud -> estado de la API y de la base de datos (lo usa el cliente al conectarse).
[ApiController]
[Route("api/salud")]
public class SaludController : ControladorBase
{
    private SaludServicio servicio;

    public SaludController(SaludServicio servicio)
    {
        this.servicio = servicio;
    }

    [HttpGet]
    public IActionResult Consultar()
    {
        return Ejecutar(() => servicio.Consultar());
    }
}
