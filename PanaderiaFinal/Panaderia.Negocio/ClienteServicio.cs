// CAPA DE NEGOCIO: reglas de los clientes.
public class ClienteServicio
{
    private ClienteRepositorio clientes;
    private Convertidor convertidor;

    public ClienteServicio(ClienteRepositorio clientes, Convertidor convertidor)
    {
        this.clientes = clientes;
        this.convertidor = convertidor;
    }

    public List<ClienteDto> Listar()
    {
        return clientes.Listar().Select(c => convertidor.ADto(c)).ToList();
    }

    // SOBRECARGA: Listar() trae todos; Listar(texto) busca por nombre o teléfono.
    public List<ClienteDto> Listar(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return Listar();
        }
        return clientes.Listar(texto).Select(c => convertidor.ADto(c)).ToList();
    }

    public ClienteDto Obtener(int id)
    {
        Cliente? cliente = clientes.BuscarPorId(id);
        if (cliente == null)
        {
            throw new KeyNotFoundException("No existe el cliente " + id + ".");
        }
        return convertidor.ADto(cliente);
    }

    public ClienteDto Crear(ClienteDto dto)
    {
        Cliente cliente = new Cliente(dto.Nombre, dto.Telefono, dto.Email);
        cliente.Validar();
        clientes.Insertar(cliente);
        return convertidor.ADto(cliente);
    }

    public ClienteDto Actualizar(int id, ClienteDto dto)
    {
        Cliente cliente = new Cliente(id, dto.Nombre, dto.Telefono, dto.Email);

        if (!clientes.Actualizar(cliente))
        {
            throw new KeyNotFoundException("No existe el cliente " + id + ".");
        }

        return convertidor.ADto(cliente);
    }

    public void Eliminar(int id)
    {
        if (!clientes.Eliminar(id))
        {
            throw new KeyNotFoundException("No existe el cliente " + id + ".");
        }
    }
}
