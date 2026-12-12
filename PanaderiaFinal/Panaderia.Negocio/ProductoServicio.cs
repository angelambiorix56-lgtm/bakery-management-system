// CAPA DE NEGOCIO: reglas de los productos (validaciones, tipos, búsquedas).
public class ProductoServicio
{
    private ProductoRepositorio productos;
    private CategoriaRepositorio categorias;
    private ProductoFabrica fabrica;
    private Convertidor convertidor;

    public ProductoServicio(ProductoRepositorio productos, CategoriaRepositorio categorias, ProductoFabrica fabrica, Convertidor convertidor)
    {
        this.productos = productos;
        this.categorias = categorias;
        this.fabrica = fabrica;
        this.convertidor = convertidor;
    }

    public List<ProductoDto> Listar()
    {
        return ADtos(productos.Listar());
    }

    public ProductoDto Obtener(int codigo)
    {
        Producto? producto = productos.BuscarPorCodigo(codigo);
        if (producto == null)
        {
            throw new KeyNotFoundException("No existe el producto " + codigo + ".");
        }
        return convertidor.ADto(producto);
    }

    // SOBRECARGA DE MÉTODOS: tres formas de buscar con el mismo nombre.
    public List<ProductoDto> Buscar(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            return Listar();
        }
        return ADtos(productos.Buscar(nombre));
    }

    public List<ProductoDto> Buscar(int categoriaId)
    {
        return ADtos(productos.Buscar(categoriaId));
    }

    public List<ProductoDto> Buscar(decimal minimo, decimal maximo)
    {
        if (minimo < 0 || maximo < 0)
        {
            throw new ArgumentException("El rango de precios no puede ser negativo.");
        }
        if (minimo > maximo)
        {
            throw new ArgumentException("El precio mínimo no puede ser mayor que el máximo.");
        }
        return ADtos(productos.Buscar(minimo, maximo));
    }

    public List<ProductoDto> BuscarPorTipo(string tipo)
    {
        // La fábrica valida que el tipo exista (lanza error si no es Pan, Bizcocho o Bebida).
        fabrica.UnidadDe(tipo);
        return ADtos(productos.BuscarPorTipo(tipo));
    }

    public List<TipoProductoDto> TiposDisponibles()
    {
        List<TipoProductoDto> tipos = new List<TipoProductoDto>();
        foreach (string nombre in fabrica.TiposDisponibles())
        {
            TipoProductoDto tipo = new TipoProductoDto();
            tipo.Nombre = nombre;
            tipo.UnidadMedida = fabrica.UnidadDe(nombre);
            tipos.Add(tipo);
        }
        return tipos;
    }

    public ProductoDto Crear(ProductoDto dto)
    {
        Categoria categoria = ObtenerCategoria(dto.CategoriaId);
        Producto producto = fabrica.Crear(dto.Tipo, dto.Nombre, categoria, new Precio(dto.Precio), dto.Stock, dto.Medida);
        producto.Validar();

        if (productos.ExisteNombre(producto.Nombre, 0))
        {
            throw new InvalidOperationException("Ya existe un producto con ese nombre.");
        }

        productos.Insertar(producto);
        return convertidor.ADto(producto);
    }

    public ProductoDto Actualizar(int codigo, ProductoDto dto)
    {
        Categoria categoria = ObtenerCategoria(dto.CategoriaId);
        Producto producto = fabrica.Crear(dto.Tipo, codigo, dto.Nombre, categoria, new Precio(dto.Precio), dto.Stock, dto.Medida);
        producto.Validar();

        if (productos.ExisteNombre(producto.Nombre, codigo))
        {
            throw new InvalidOperationException("Ya existe otro producto con ese nombre.");
        }
        if (!productos.Actualizar(producto))
        {
            throw new KeyNotFoundException("No existe el producto " + codigo + ".");
        }

        return convertidor.ADto(producto);
    }

    public void Eliminar(int codigo)
    {
        if (!productos.Eliminar(codigo))
        {
            throw new KeyNotFoundException("No existe el producto " + codigo + ".");
        }
    }

    private Categoria ObtenerCategoria(int id)
    {
        Categoria? categoria = categorias.BuscarPorId(id);
        if (categoria == null)
        {
            throw new KeyNotFoundException("La categoría " + id + " no existe.");
        }
        return categoria;
    }

    private List<ProductoDto> ADtos(List<Producto> lista)
    {
        List<ProductoDto> dtos = new List<ProductoDto>(lista.Count);
        foreach (Producto producto in lista)
        {
            dtos.Add(convertidor.ADto(producto));
        }
        return dtos;
    }
}
