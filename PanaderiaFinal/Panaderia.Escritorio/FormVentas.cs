// Pantalla de ventas: arma una venta (la API calcula descuentos, impuestos y total) y muestra el historial.
// El diseño visual está en FormVentas.Designer.cs.
public partial class FormVentas : Form
{
    private Ayuda ayuda = null!;
    private ApiCliente Api = null!;

    private VentaDto cotizacion = new VentaDto();
    private List<ProductoDto> productos = new List<ProductoDto>();
    private List<VentaDto> ventas = new List<VentaDto>();
    private int idVentaMostrada = 0;

    public FormVentas()
    {
        ayuda = new Ayuda(this);
        InitializeComponent();
        dtpDesde.Value = DateTime.Today.AddDays(-30);
        dtpHasta.Value = DateTime.Today;
    }

    public FormVentas(ApiCliente api) : this()
    {
        Api = api;
    }

    private async void FormVentas_Load(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(CargarInicialAsync);
    }

    // Muestra cada producto con su stock en la lista desplegable.
    private void cmbProducto_Format(object? sender, ListControlConvertEventArgs e)
    {
        ProductoDto? producto = e.ListItem as ProductoDto;
        if (producto != null)
        {
            e.Value = producto.Nombre + "  (stock " + producto.Stock + ")";
        }
    }

    private async void btnAgregar_Click(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(AgregarAsync);
    }

    private async void btnQuitar_Click(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(QuitarAsync);
    }

    private void btnVaciar_Click(object? sender, EventArgs e)
    {
        Vaciar();
    }

    private async void btnRegistrar_Click(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(RegistrarAsync);
    }

    private async void btnFiltrar_Click(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(FiltrarAsync);
    }

    private async void btnVerTodas_Click(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(CargarHistorialAsync);
    }

    private async void gridVentas_SelectionChanged(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(CargarDetalleAsync);
    }

    // ---------------------- NUEVA VENTA ------------------------------
    private async Task CargarInicialAsync()
    {
        List<ClienteDto> clientes = await Api.Obtener<List<ClienteDto>>("api/clientes");

        ClienteDto consumidor = new ClienteDto();
        consumidor.Id = 0;
        consumidor.Nombre = "Consumidor final";
        clientes.Insert(0, consumidor);
        cmbCliente.DataSource = clientes;

        await CargarProductosAsync();
        await CargarHistorialAsync();
    }

    private async Task CargarProductosAsync()
    {
        List<ProductoDto> todos = await Api.Obtener<List<ProductoDto>>("api/productos");
        productos = todos.Where(p => p.Stock > 0).ToList();
        cmbProducto.DataSource = productos;
    }

    // Crea una solicitud con lo que hay en el carrito y el cliente elegido (solo códigos y cantidades:
    // los precios los calcula siempre el servidor).
    private VentaDto ArmarSolicitud()
    {
        VentaDto solicitud = new VentaDto();

        if (cmbCliente.SelectedValue is int clienteId && clienteId > 0)
        {
            solicitud.ClienteId = clienteId;
        }

        foreach (DetalleVentaDto linea in cotizacion.Detalles)
        {
            DetalleVentaDto copia = new DetalleVentaDto();
            copia.ProductoCodigo = linea.ProductoCodigo;
            copia.Cantidad = linea.Cantidad;
            solicitud.Detalles.Add(copia);
        }

        return solicitud;
    }

    private async Task AgregarAsync()
    {
        ProductoDto? producto = cmbProducto.SelectedItem as ProductoDto;
        if (producto == null)
        {
            ayuda.MostrarError("Seleccione un producto.");
            return;
        }

        int cantidad = (int)nudCantidad.Value;
        VentaDto solicitud = ArmarSolicitud();
        DetalleVentaDto? existente = solicitud.Detalles.FirstOrDefault(d => d.ProductoCodigo == producto.Codigo);

        if (existente != null)
        {
            existente.Cantidad += cantidad;
        }
        else
        {
            DetalleVentaDto nueva = new DetalleVentaDto();
            nueva.ProductoCodigo = producto.Codigo;
            nueva.Cantidad = cantidad;
            solicitud.Detalles.Add(nueva);
        }

        await CotizarAsync(solicitud);
    }

    private async Task QuitarAsync()
    {
        if (gridCarrito.SelectedRows.Count == 0)
        {
            ayuda.MostrarError("Seleccione la línea que desea quitar.");
            return;
        }

        int indice = gridCarrito.SelectedRows[0].Index;
        if (indice < 0 || indice >= cotizacion.Detalles.Count)
        {
            return;
        }

        int codigo = cotizacion.Detalles[indice].ProductoCodigo;
        VentaDto solicitud = ArmarSolicitud();
        solicitud.Detalles.RemoveAll(d => d.ProductoCodigo == codigo);

        if (solicitud.Detalles.Count == 0)
        {
            Vaciar();
            return;
        }

        await CotizarAsync(solicitud);
    }

    // Pide a la API que calcule la venta. Si falla (por ejemplo, no hay stock), el carrito queda como estaba.
    private async Task CotizarAsync(VentaDto solicitud)
    {
        cotizacion = await Api.Crear<VentaDto>("api/ventas/cotizar", solicitud);
        MostrarCarrito();
    }

    private void Vaciar()
    {
        cotizacion = new VentaDto();
        MostrarCarrito();
    }

    private void MostrarCarrito()
    {
        gridCarrito.DataSource = cotizacion.Detalles.Select(d => new
        {
            d.ProductoCodigo,
            d.ProductoNombre,
            d.Cantidad,
            PrecioUnitario = d.PrecioUnitario.ToString("N2"),
            Subtotal = d.Subtotal.ToString("N2")
        }).ToList();

        ayuda.PonerEncabezados(gridCarrito, "Código", "Producto", "Cantidad", "Precio unitario (RD$)", "Total de la línea (RD$)");
        gridCarrito.ClearSelection();
        lblTotal.Text = "Total: RD$ " + cotizacion.Total.ToString("N2");
    }

    private async Task RegistrarAsync()
    {
        if (cotizacion.Detalles.Count == 0)
        {
            ayuda.MostrarError("Agregue al menos un producto a la venta.");
            return;
        }

        VentaDto registrada = await Api.Crear<VentaDto>("api/ventas", ArmarSolicitud());
        ayuda.MostrarInfo("Venta No. " + registrada.Id + " registrada.\nTotal: RD$ " + registrada.Total.ToString("N2"));

        Vaciar();
        await CargarProductosAsync();
        await CargarHistorialAsync();
    }

    // ---------------------- HISTORIAL --------------------------------
    private async Task CargarHistorialAsync()
    {
        await CargarVentasAsync("api/ventas");
    }

    private async Task FiltrarAsync()
    {
        string ruta = "api/ventas?desde=" + dtpDesde.Value.ToString("yyyy-MM-dd")
                    + "&hasta=" + dtpHasta.Value.ToString("yyyy-MM-dd");
        await CargarVentasAsync(ruta);
    }

    private async Task CargarVentasAsync(string ruta)
    {
        ventas = await Api.Obtener<List<VentaDto>>(ruta);
        idVentaMostrada = 0;

        gridVentas.DataSource = ventas.Select(v => new
        {
            v.Id,
            Fecha = v.Fecha.ToString("dd/MM/yyyy hh:mm tt"),
            Cliente = v.ClienteNombre,
            Total = v.Total.ToString("N2")
        }).ToList();

        ayuda.PonerEncabezados(gridVentas, "No.", "Fecha", "Cliente", "Total (RD$)");
        await CargarDetalleAsync();
    }

    // Al elegir una venta, trae sus líneas.
    private async Task CargarDetalleAsync()
    {
        if (gridVentas.SelectedRows.Count == 0)
        {
            gridDetalle.DataSource = null;
            return;
        }

        int indice = gridVentas.SelectedRows[0].Index;
        if (indice < 0 || indice >= ventas.Count)
        {
            return;
        }

        int id = ventas[indice].Id;
        if (id == idVentaMostrada)
        {
            return;
        }
        idVentaMostrada = id;

        VentaDto venta = await Api.Obtener<VentaDto>("api/ventas/" + id);

        // Si mientras tanto se eligió otra venta, se descarta esta respuesta.
        if (id != idVentaMostrada)
        {
            return;
        }

        gridDetalle.DataSource = venta.Detalles.Select(d => new
        {
            d.ProductoNombre,
            d.Cantidad,
            PrecioUnitario = d.PrecioUnitario.ToString("N2"),
            Subtotal = d.Subtotal.ToString("N2")
        }).ToList();

        ayuda.PonerEncabezados(gridDetalle, "Producto", "Cantidad", "Precio unitario (RD$)", "Total de la línea (RD$)");
        gridDetalle.ClearSelection();
    }
}
