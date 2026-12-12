// CAPA DE DATOS: guarda y lee categorías en SQL Server.
public class CategoriaRepositorio
{
    private ConexionBD conexion;

    public CategoriaRepositorio(ConexionBD conexion)
    {
        this.conexion = conexion;
    }

    public List<Categoria> Listar()
    {
        List<object[]> filas = conexion.Consultar("SELECT Id, Nombre FROM Categorias ORDER BY Nombre", new Dictionary<string, object?>());

        // OPTIMIZACIÓN: la lista se crea con la capacidad exacta para no reservar memoria de más.
        List<Categoria> categorias = new List<Categoria>(filas.Count);
        foreach (object[] fila in filas)
        {
            categorias.Add(Armar(fila));
        }
        return categorias;
    }

    public Categoria? BuscarPorId(int id)
    {
        List<object[]> filas = conexion.Consultar(
            "SELECT Id, Nombre FROM Categorias WHERE Id = @id",
            new Dictionary<string, object?> { { "@id", id } });

        if (filas.Count == 0)
        {
            return null;
        }
        return Armar(filas[0]);
    }

    public Categoria Insertar(Categoria categoria)
    {
        int id = conexion.EjecutarNumero(
            "INSERT INTO Categorias (Nombre) OUTPUT INSERTED.Id VALUES (@nombre)",
            new Dictionary<string, object?> { { "@nombre", categoria.Nombre } });

        categoria.AsignarId(id);
        return categoria;
    }

    public bool Actualizar(Categoria categoria)
    {
        int filas = conexion.Ejecutar(
            "UPDATE Categorias SET Nombre = @nombre WHERE Id = @id",
            new Dictionary<string, object?> { { "@nombre", categoria.Nombre }, { "@id", categoria.Id } });

        return filas > 0;
    }

    public bool Eliminar(int id)
    {
        int filas = conexion.Ejecutar(
            "DELETE FROM Categorias WHERE Id = @id",
            new Dictionary<string, object?> { { "@id", id } });

        return filas > 0;
    }

    // Indica si otra categoría (distinta a idIgnorado) ya usa ese nombre.
    public bool ExisteNombre(string nombre, int idIgnorado)
    {
        int cantidad = conexion.EjecutarNumero(
            "SELECT COUNT(*) FROM Categorias WHERE Nombre = @nombre AND Id <> @id",
            new Dictionary<string, object?> { { "@nombre", nombre }, { "@id", idIgnorado } });

        return cantidad > 0;
    }

    private Categoria Armar(object[] fila)
    {
        return new Categoria(Convert.ToInt32(fila[0]), Convert.ToString(fila[1]) ?? "");
    }
}
