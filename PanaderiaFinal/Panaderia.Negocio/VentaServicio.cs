// CAPA DE NEGOCIO: reglas de las ventas (stock, descuentos, impuestos y totales).
public class VentaServicio
{
    private VentaRepositorio ventas;
    private ProductoRepositorio productos;
    private ClienteRepositorio clientes;
    private Convertidor convertidor;

    public VentaServicio(VentaRepositorio ventas, ProductoRepositorio productos, ClienteRepositorio clientes, Convertidor convertidor)
    {
        this.ventas = ventas;
        this.productos = productos;
        this.clientes = clientes;
        this.convertidor = convertidor;
    }

    public List<VentaDto> Listar()
    {
        return ADtos(ventas.Listar());
    }

    // SOBRECARGA: todas las ventas, o solo las de un rango de fechas.
    public List<VentaDto> Listar(DateTime desde, DateTime hasta)
    {
        if (desde.Date > hasta.Date)
        {
            throw new ArgumentException("La fecha inicial no puede ser mayor que la final.");
        }
        return ADtos(ventas.Listar(desde, hasta));
    }

    public VentaDto Obtener(int id)
    {
        Venta? venta = ventas.BuscarPorId(id);
        if (venta == null)
        {
            throw new KeyNotFoundException("No existe la venta " + id + ".");
        }
        return convertidor.ADto(venta);
    }

    // Calcula la venta (precios, descuentos, impuestos, total) sin guardarla.
    public VentaDto Cotizar(VentaDto dto)
    {
        Venta venta = ArmarVenta(dto);
        return convertidor.ADto(venta);
    }

    public VentaDto Registrar(VentaDto dto)
    {
        Venta venta = ArmarVenta(dto);
        venta.Validar();
        ventas.Registrar(venta);
        return convertidor.ADto(venta);
    }

    // Arma la venta a partir de lo que pidió el cliente. Los precios los pone el servidor, nunca el cliente.
    private Venta ArmarVenta(VentaDto dto)
    {
        if (dto.Detalles.Count == 0)
        {
            throw new ArgumentException("La venta debe tener al menos un producto.");
        }
        if (dto.Detalles.Count > 100)
        {
            throw new ArgumentException("Una venta no puede tener más de 100 productos distintos.");
        }

        Venta venta = new Venta(dto.ClienteId);

        if (dto.ClienteId.HasValue)
        {
            Cliente? cliente = clientes.BuscarPorId(dto.ClienteId.Value);
            if (cliente == null)
            {
                throw new KeyNotFoundException("El cliente indicado no existe.");
            }
            venta.ClienteNombre = cliente.Nombre;
        }

        // OPTIMIZACIÓN: se traen todos los productos de la venta en UNA sola consulta.
        List<int> codigos = dto.Detalles.Select(d => d.ProductoCodigo).Distinct().ToList();
        Dictionary<int, Producto> encontrados = productos.BuscarPorCodigos(codigos).ToDictionary(p => p.Codigo);

        foreach (DetalleVentaDto linea in dto.Detalles)
        {
            if (!encontrados.ContainsKey(linea.ProductoCodigo))
            {
                throw new KeyNotFoundException("El producto " + linea.ProductoCodigo + " no existe.");
            }
            venta.AgregarDetalle(encontrados[linea.ProductoCodigo], linea.Cantidad);
        }

        return venta;
    }

    private List<VentaDto> ADtos(List<Venta> lista)
    {
        List<VentaDto> dtos = new List<VentaDto>(lista.Count);
        foreach (Venta venta in lista)
        {
            dtos.Add(convertidor.ADto(venta));
        }
        return dtos;
    }
}
