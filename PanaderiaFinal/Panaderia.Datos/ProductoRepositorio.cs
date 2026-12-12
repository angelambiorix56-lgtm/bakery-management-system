// CAPA DE DATOS: guarda y lee productos en SQL Server.
// En la tabla Productos la columna Tipo indica si la fila es un Pan, un Bizcocho o una Bebida;
// la fábrica crea el objeto de la clase correcta al leer.
public class ProductoRepositorio
{
    private ConexionBD conexion;
    private ProductoFabrica fabrica;

    // OPTIMIZACIÓN: una sola consulta con JOIN trae el producto y su categoría (sin consultas extra por cada fila).
    private string consultaBase =
        "SELECT p.Codigo, p.Tipo, p.Nombre, p.Precio, p.Stock, p.Medida, c.Id, c.Nombre " +
        "FROM Productos p INNER JOIN Categorias c ON c.Id = p.CategoriaId ";

    public ProductoRepositorio(ConexionBD conexion, ProductoFabrica fabrica)
    {
        this.conexion = conexion;
        this.fabrica = fabrica;
    }

    public List<Producto> Listar()
    {
        return Consultar("", new Dictionary<string, object?>());
    }

    public Producto? BuscarPorCodigo(int codigo)
    {
        List<Producto> productos = Consultar(
            "WHERE p.Codigo = @codigo",
            new Dictionary<string, object?> { { "@codigo", codigo } });

        if (productos.Count == 0)
        {
            return null;
        }
        return productos[0];
    }

    // OPTIMIZACIÓN: trae varios productos en UNA consulta (IN) en vez de una consulta por producto.
    public List<Producto> BuscarPorCodigos(List<int> codigos)
    {
        if (codigos.Count == 0)
        {
            return new List<Producto>();
        }

        Dictionary<string, object?> parametros = new Dictionary<string, object?>();
        List<string> nombres = new List<string>(codigos.Count);
        for (int i = 0; i < codigos.Count; i++)
        {
            string nombre = "@c" + i;
            nombres.Add(nombre);
            parametros.Add(nombre, codigos[i]);
        }

        return Consultar("WHERE p.Codigo IN (" + string.Join(", ", nombres) + ")", parametros);
    }

    // SOBRECARGA DE MÉTODOS: Buscar por nombre, por categoría o por rango de precio.
    public List<Producto> Buscar(string nombre)
    {
        return Consultar(
            "WHERE p.Nombre LIKE @texto",
            new Dictionary<string, object?> { { "@texto", "%" + nombre.Trim() + "%" } });
    }

    public List<Producto> Buscar(int categoriaId)
    {
        return Consultar(
            "WHERE p.CategoriaId = @categoria",
            new Dictionary<string, object?> { { "@categoria", categoriaId } });
    }

    public List<Producto> Buscar(decimal minimo, decimal maximo)
    {
        return Consultar(
            "WHERE p.Precio BETWEEN @minimo AND @maximo",
            new Dictionary<string, object?> { { "@minimo", minimo }, { "@maximo", maximo } });
    }

    public List<Producto> BuscarPorTipo(string tipo)
    {
        return Consultar(
            "WHERE p.Tipo = @tipo",
            new Dictionary<string, object?> { { "@tipo", tipo.Trim() } });
    }

    public Producto Insertar(Producto producto)
    {
        int codigo = conexion.EjecutarNumero(
            "INSERT INTO Productos (Tipo, Nombre, CategoriaId, Precio, Stock, Medida) OUTPUT INSERTED.Codigo " +
            "VALUES (@tipo, @nombre, @categoria, @precio, @stock, @medida)",
            ParametrosDe(producto));

        producto.AsignarId(codigo);
        return producto;
    }

    public bool Actualizar(Producto producto)
    {
        Dictionary<string, object?> parametros = ParametrosDe(producto);
        parametros.Add("@codigo", producto.Codigo);

        int filas = conexion.Ejecutar(
            "UPDATE Productos SET Tipo = @tipo, Nombre = @nombre, CategoriaId = @categoria, " +
            "Precio = @precio, Stock = @stock, Medida = @medida WHERE Codigo = @codigo",
            parametros);

        return filas > 0;
    }

    public bool Eliminar(int codigo)
    {
        int filas = conexion.Ejecutar(
            "DELETE FROM Productos WHERE Codigo = @codigo",
            new Dictionary<string, object?> { { "@codigo", codigo } });

        return filas > 0;
    }

    // Indica si otro producto (distinto a codigoIgnorado) ya usa ese nombre.
    public bool ExisteNombre(string nombre, int codigoIgnorado)
    {
        int cantidad = conexion.EjecutarNumero(
            "SELECT COUNT(*) FROM Productos WHERE Nombre = @nombre AND Codigo <> @codigo",
            new Dictionary<string, object?> { { "@nombre", nombre }, { "@codigo", codigoIgnorado } });

        return cantidad > 0;
    }

    private Dictionary<string, object?> ParametrosDe(Producto producto)
    {
        return new Dictionary<string, object?>
        {
            { "@tipo", producto.Tipo },
            { "@nombre", producto.Nombre },
            { "@categoria", producto.Categoria.Id },
            { "@precio", producto.Precio.Monto },
            { "@stock", producto.Stock },
            { "@medida", producto.Medida }
        };
    }

    private List<Producto> Consultar(string filtro, Dictionary<string, object?> parametros)
    {
        List<object[]> filas = conexion.Consultar(consultaBase + filtro + " ORDER BY p.Codigo", parametros);
        List<Producto> productos = new List<Producto>(filas.Count);

        foreach (object[] fila in filas)
        {
            Categoria categoria = new Categoria(Convert.ToInt32(fila[6]), Convert.ToString(fila[7]) ?? "");
            Precio precio = new Precio(Convert.ToDecimal(fila[3]));

            productos.Add(fabrica.Crear(
                Convert.ToString(fila[1]) ?? "",
                Convert.ToInt32(fila[0]),
                Convert.ToString(fila[2]) ?? "",
                categoria,
                precio,
                Convert.ToInt32(fila[4]),
                Convert.ToDecimal(fila[5])));
        }

        return productos;
    }
}
