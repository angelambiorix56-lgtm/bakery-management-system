// CAPA DE NEGOCIO: reglas de las categorías. Usa la capa de datos y devuelve DTO.
public class CategoriaServicio
{
    private CategoriaRepositorio categorias;
    private Convertidor convertidor;

    public CategoriaServicio(CategoriaRepositorio categorias, Convertidor convertidor)
    {
        this.categorias = categorias;
        this.convertidor = convertidor;
    }

    public List<CategoriaDto> Listar()
    {
        return categorias.Listar().Select(c => convertidor.ADto(c)).ToList();
    }

    public CategoriaDto Obtener(int id)
    {
        Categoria? categoria = categorias.BuscarPorId(id);
        if (categoria == null)
        {
            throw new KeyNotFoundException("No existe la categoría " + id + ".");
        }
        return convertidor.ADto(categoria);
    }

    public CategoriaDto Crear(CategoriaDto dto)
    {
        Categoria categoria = new Categoria(dto.Nombre);
        categoria.Validar();

        if (categorias.ExisteNombre(categoria.Nombre, 0))
        {
            throw new InvalidOperationException("Ya existe una categoría con ese nombre.");
        }

        categorias.Insertar(categoria);
        return convertidor.ADto(categoria);
    }

    public CategoriaDto Actualizar(int id, CategoriaDto dto)
    {
        Categoria categoria = new Categoria(id, dto.Nombre);

        if (categorias.ExisteNombre(categoria.Nombre, id))
        {
            throw new InvalidOperationException("Ya existe otra categoría con ese nombre.");
        }
        if (!categorias.Actualizar(categoria))
        {
            throw new KeyNotFoundException("No existe la categoría " + id + ".");
        }

        return convertidor.ADto(categoria);
    }

    public void Eliminar(int id)
    {
        if (!categorias.Eliminar(id))
        {
            throw new KeyNotFoundException("No existe la categoría " + id + ".");
        }
    }
}
