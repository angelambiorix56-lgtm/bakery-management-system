// CAPA DE DATOS: guarda y lee clientes en SQL Server.
public class ClienteRepositorio
{
    private ConexionBD conexion;

    public ClienteRepositorio(ConexionBD conexion)
    {
        this.conexion = conexion;
    }

    public List<Cliente> Listar()
    {
        List<object[]> filas = conexion.Consultar(
            "SELECT Id, Nombre, Telefono, Email FROM Clientes ORDER BY Nombre", new Dictionary<string, object?>());
        return Armar(filas);
    }

    // SOBRECARGA: Listar() trae todos; Listar(texto) filtra por nombre o teléfono.
    public List<Cliente> Listar(string texto)
    {
        List<object[]> filas = conexion.Consultar(
            "SELECT Id, Nombre, Telefono, Email FROM Clientes WHERE Nombre LIKE @texto OR Telefono LIKE @texto ORDER BY Nombre",
            new Dictionary<string, object?> { { "@texto", "%" + texto.Trim() + "%" } });
        return Armar(filas);
    }

    public Cliente? BuscarPorId(int id)
    {
        List<object[]> filas = conexion.Consultar(
            "SELECT Id, Nombre, Telefono, Email FROM Clientes WHERE Id = @id",
            new Dictionary<string, object?> { { "@id", id } });

        if (filas.Count == 0)
        {
            return null;
        }
        return Armar(filas)[0];
    }

    public Cliente Insertar(Cliente cliente)
    {
        int id = conexion.EjecutarNumero(
            "INSERT INTO Clientes (Nombre, Telefono, Email) OUTPUT INSERTED.Id VALUES (@nombre, @telefono, @email)",
            new Dictionary<string, object?> { { "@nombre", cliente.Nombre }, { "@telefono", cliente.Telefono }, { "@email", cliente.Email } });

        cliente.AsignarId(id);
        return cliente;
    }

    public bool Actualizar(Cliente cliente)
    {
        int filas = conexion.Ejecutar(
            "UPDATE Clientes SET Nombre = @nombre, Telefono = @telefono, Email = @email WHERE Id = @id",
            new Dictionary<string, object?> { { "@nombre", cliente.Nombre }, { "@telefono", cliente.Telefono }, { "@email", cliente.Email }, { "@id", cliente.Id } });

        return filas > 0;
    }

    public bool Eliminar(int id)
    {
        int filas = conexion.Ejecutar(
            "DELETE FROM Clientes WHERE Id = @id",
            new Dictionary<string, object?> { { "@id", id } });

        return filas > 0;
    }

    private List<Cliente> Armar(List<object[]> filas)
    {
        List<Cliente> clientes = new List<Cliente>(filas.Count);
        foreach (object[] fila in filas)
        {
            clientes.Add(new Cliente(
                Convert.ToInt32(fila[0]),
                Convert.ToString(fila[1]) ?? "",
                Convert.ToString(fila[2]) ?? "",
                Convert.ToString(fila[3]) ?? ""));
        }
        return clientes;
    }
}
