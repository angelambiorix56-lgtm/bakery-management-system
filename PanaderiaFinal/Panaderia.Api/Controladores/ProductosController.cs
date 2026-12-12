// CRUD y búsquedas de productos.
//   GET api/productos                     -> todos
//   GET api/productos?nombre=pan          -> por nombre
//   GET api/productos?categoriaId=1       -> por categoría
//   GET api/productos?minimo=10&maximo=50 -> por rango de precio
//   GET api/productos?tipo=Bebida         -> por tipo
//   GET api/productos/tipos               -> tipos disponibles con su unidad
//   GET api/productos/{codigo}, POST, PUT {codigo}, DELETE {codigo}
[ApiController]
[Route("api/productos")]
public class ProductosController : ControladorBase
{
    private ProductoServicio servicio;

    public ProductosController(ProductoServicio servicio)
    {
        this.servicio = servicio;
    }

    [HttpGet]
    public IActionResult Listar([FromQuery] string? nombre, [FromQuery] int? categoriaId,
        [FromQuery] decimal? minimo, [FromQuery] decimal? maximo, [FromQuery] string? tipo)
    {
        return Ejecutar(() =>
        {
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                return servicio.Buscar(nombre);
            }
            if (categoriaId.HasValue)
            {
                return servicio.Buscar(categoriaId.Value);
            }
            if (minimo.HasValue || maximo.HasValue)
            {
                return servicio.Buscar(minimo ?? 0m, maximo ?? 99999999m);
            }
            if (!string.IsNullOrWhiteSpace(tipo))
            {
                return servicio.BuscarPorTipo(tipo);
            }
            return servicio.Listar();
        });
    }

    [HttpGet("tipos")]
    public IActionResult Tipos()
    {
        return Ejecutar(() => servicio.TiposDisponibles());
    }

    [HttpGet("{codigo:int}")]
    public IActionResult Obtener(int codigo)
    {
        return Ejecutar(() => servicio.Obtener(codigo));
    }

    [HttpPost]
    public IActionResult Crear([FromBody] ProductoDto dto)
    {
        return Ejecutar(() => servicio.Crear(dto));
    }

    [HttpPut("{codigo:int}")]
    public IActionResult Actualizar(int codigo, [FromBody] ProductoDto dto)
    {
        return Ejecutar(() => servicio.Actualizar(codigo, dto));
    }

    [HttpDelete("{codigo:int}")]
    public IActionResult Eliminar(int codigo)
    {
        return Ejecutar(() =>
        {
            servicio.Eliminar(codigo);
            return Mensaje("Producto eliminado.");
        });
    }
}
