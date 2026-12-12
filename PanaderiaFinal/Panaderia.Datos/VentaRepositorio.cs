// CAPA DE DATOS: guarda y lee ventas en SQL Server.
public class VentaRepositorio
{
    private ConexionBD conexion;

    private string consultaBase =
        "SELECT v.Id, v.Fecha, v.ClienteId, ISNULL(c.Nombre, N'Consumidor final'), v.Total " +
        "FROM Ventas v LEFT JOIN Clientes c ON c.Id = v.ClienteId ";

    public VentaRepositorio(ConexionBD conexion)
    {
        this.conexion = conexion;
    }

    // Registra la venta completa en UNA transacción: cabecera + líneas + descuento de stock.
    // Si algo falla (por ejemplo, no hay stock), no se guarda nada.
    public Venta Registrar(Venta venta)
    {
        List<ComandoSql> comandos = new List<ComandoSql>();

        ComandoSql cabecera = new ComandoSql();
        cabecera.Sql = "INSERT INTO Ventas (Fecha, ClienteId, Total) OUTPUT INSERTED.Id VALUES (@fecha, @cliente, @total)";
        cabecera.Parametros = new Dictionary<string, object?>
        {
            { "@fecha", venta.Fecha },
            { "@cliente", venta.ClienteId },
            { "@total", venta.Total }
        };
        cabecera.GuardarResultadoComo = "@ventaId";
        comandos.Add(cabecera);

        foreach (DetalleVenta detalle in venta.Detalles)
        {
            ComandoSql linea = new ComandoSql();
            linea.Sql = "INSERT INTO DetallesVenta (VentaId, ProductoCodigo, ProductoNombre, Cantidad, PrecioUnitario, Subtotal) " +
                        "VALUES (@ventaId, @producto, @nombre, @cantidad, @precio, @subtotal)";
            linea.Parametros = new Dictionary<string, object?>
            {
                { "@producto", detalle.ProductoCodigo },
                { "@nombre", detalle.ProductoNombre },
                { "@cantidad", detalle.Cantidad },
                { "@precio", detalle.PrecioUnitario },
                { "@subtotal", detalle.Subtotal }
            };
            comandos.Add(linea);

            // El WHERE con "Stock >= @cantidad" evita que dos ventas al mismo tiempo dejen el stock en negativo.
            ComandoSql descuento = new ComandoSql();
            descuento.Sql = "UPDATE Productos SET Stock = Stock - @cantidad WHERE Codigo = @producto AND Stock >= @cantidad";
            descuento.Parametros = new Dictionary<string, object?>
            {
                { "@producto", detalle.ProductoCodigo },
                { "@cantidad", detalle.Cantidad }
            };
            descuento.DebeAfectarFilas = true;
            descuento.MensajeSiNoAfecta = "Stock insuficiente de " + detalle.ProductoNombre + ".";
            comandos.Add(descuento);
        }

        Dictionary<string, int> resultados = conexion.EjecutarTransaccion(comandos);
        venta.AsignarId(resultados["@ventaId"]);
        return venta;
    }

    // SOBRECARGA: Listar() trae todas las ventas; Listar(desde, hasta) solo las de ese rango de fechas.
    public List<Venta> Listar()
    {
        List<object[]> filas = conexion.Consultar(
            consultaBase + "ORDER BY v.Fecha DESC, v.Id DESC", new Dictionary<string, object?>());
        return ArmarCabeceras(filas);
    }

    public List<Venta> Listar(DateTime desde, DateTime hasta)
    {
        List<object[]> filas = conexion.Consultar(
            consultaBase + "WHERE v.Fecha >= @desde AND v.Fecha < @hasta ORDER BY v.Fecha DESC, v.Id DESC",
            new Dictionary<string, object?> { { "@desde", desde.Date }, { "@hasta", hasta.Date.AddDays(1) } });
        return ArmarCabeceras(filas);
    }

    // Trae una venta con todas sus líneas.
    public Venta? BuscarPorId(int id)
    {
        List<object[]> filas = conexion.Consultar(
            consultaBase + "WHERE v.Id = @id",
            new Dictionary<string, object?> { { "@id", id } });

        if (filas.Count == 0)
        {
            return null;
        }

        Venta venta = ArmarCabeceras(filas)[0];

        List<object[]> lineas = conexion.Consultar(
            "SELECT ProductoCodigo, ProductoNombre, Cantidad, PrecioUnitario, Subtotal FROM DetallesVenta WHERE VentaId = @id ORDER BY Id",
            new Dictionary<string, object?> { { "@id", id } });

        foreach (object[] linea in lineas)
        {
            venta.AgregarDetalle(new DetalleVenta(
                Convert.ToInt32(linea[0]),
                Convert.ToString(linea[1]) ?? "",
                Convert.ToInt32(linea[2]),
                Convert.ToDecimal(linea[3]),
                Convert.ToDecimal(linea[4])));
        }

        return venta;
    }

    private List<Venta> ArmarCabeceras(List<object[]> filas)
    {
        List<Venta> ventas = new List<Venta>(filas.Count);

        foreach (object[] fila in filas)
        {
            int? clienteId = null;
            if (fila[2] != DBNull.Value)
            {
                clienteId = Convert.ToInt32(fila[2]);
            }

            ventas.Add(new Venta(
                Convert.ToInt32(fila[0]),
                Convert.ToDateTime(fila[1]),
                clienteId,
                Convert.ToString(fila[3]) ?? "",
                Convert.ToDecimal(fila[4])));
        }

        return ventas;
    }
}
