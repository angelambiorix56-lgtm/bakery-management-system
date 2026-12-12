// CRUD de categorías:  GET api/categorias, GET api/categorias/{id}, POST, PUT {id}, DELETE {id}
[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControladorBase
{
    private CategoriaServicio servicio;

    public CategoriasController(CategoriaServicio servicio)
    {
        this.servicio = servicio;
    }

    [HttpGet]
    public IActionResult Listar()
    {
        return Ejecutar(() => servicio.Listar());
    }

    [HttpGet("{id:int}")]
    public IActionResult Obtener(int id)
    {
        return Ejecutar(() => servicio.Obtener(id));
    }

    [HttpPost]
    public IActionResult Crear([FromBody] CategoriaDto dto)
    {
        return Ejecutar(() => servicio.Crear(dto));
    }

    [HttpPut("{id:int}")]
    public IActionResult Actualizar(int id, [FromBody] CategoriaDto dto)
    {
        return Ejecutar(() => servicio.Actualizar(id, dto));
    }

    [HttpDelete("{id:int}")]
    public IActionResult Eliminar(int id)
    {
        return Ejecutar(() =>
        {
            servicio.Eliminar(id);
            return Mensaje("Categoría eliminada.");
        });
    }
}
