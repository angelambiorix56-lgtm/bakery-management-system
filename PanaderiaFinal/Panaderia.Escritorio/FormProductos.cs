// Pantalla de productos: buscar por varios criterios, agregar, modificar y eliminar.
// El tipo (Pan, Bizcocho, Bebida) decide la clase que crea el servidor y la unidad de la medida (g, lb, ml).
// El diseño visual está en FormProductos.Designer.cs.
public partial class FormProductos : Form
{
    private Ayuda ayuda = null!;
    private ApiCliente Api = null!;

    private List<ProductoDto> resultados = new List<ProductoDto>();
    private List<TipoProductoDto> tipos = new List<TipoProductoDto>();
    private int codigoActual = 0;

    public FormProductos()
    {
        ayuda = new Ayuda(this);
        InitializeComponent();
        cmbCriterio.SelectedIndex = 0;
        MostrarCriterio();
    }

    public FormProductos(ApiCliente api) : this()
    {
        Api = api;
    }

    private async void FormProductos_Load(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(CargarInicialAsync);
    }

    private void cmbCriterio_SelectedIndexChanged(object? sender, EventArgs e)
    {
        MostrarCriterio();
    }

    private void cmbTipo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ActualizarUnidad();
    }

    private void grid_SelectionChanged(object? sender, EventArgs e)
    {
        CargarSeleccion();
    }

    private async void btnBuscar_Click(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(BuscarAsync);
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(GuardarAsync);
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        Limpiar();
    }

    private async void btnEliminar_Click(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(EliminarAsync);
    }

    // Muestra solo los campos que corresponden al criterio de búsqueda elegido.
    private void MostrarCriterio()
    {
        string criterio = cmbCriterio.SelectedItem as string ?? "Todos";

        txtBuscarNombre.Visible = criterio == "Nombre";
        cmbBuscarCategoria.Visible = criterio == "Categoría";
        cmbBuscarTipo.Visible = criterio == "Tipo";

        bool rango = criterio == "Rango de precio";
        lblMinimo.Visible = rango;
        nudMinimo.Visible = rango;
        lblMaximo.Visible = rango;
        nudMaximo.Visible = rango;
    }

    private void ActualizarUnidad()
    {
        TipoProductoDto? tipo = cmbTipo.SelectedItem as TipoProductoDto;
        if (tipo == null)
        {
            lblUnidad.Text = "";
        }
        else
        {
            lblUnidad.Text = tipo.UnidadMedida;
        }
    }

    private async Task CargarInicialAsync()
    {
        tipos = await Api.Obtener<List<TipoProductoDto>>("api/productos/tipos");
        List<CategoriaDto> categorias = await Api.Obtener<List<CategoriaDto>>("api/categorias");

        // Cada lista desplegable recibe su propia copia para que no se afecten entre sí.
        cmbTipo.DataSource = new List<TipoProductoDto>(tipos);
        cmbBuscarTipo.DataSource = new List<TipoProductoDto>(tipos);
        cmbCategoria.DataSource = new List<CategoriaDto>(categorias);
        cmbBuscarCategoria.DataSource = new List<CategoriaDto>(categorias);

        ActualizarUnidad();
        await BuscarAsync();
    }

    private async Task BuscarAsync()
    {
        string criterio = cmbCriterio.SelectedItem as string ?? "Todos";
        string ruta = "api/productos";

        switch (criterio)
        {
            case "Nombre":
                string texto = txtBuscarNombre.Text.Trim();
                if (texto != "")
                {
                    ruta += "?nombre=" + Uri.EscapeDataString(texto);
                }
                break;
            case "Categoría":
                if (cmbBuscarCategoria.SelectedValue is int categoriaId)
                {
                    ruta += "?categoriaId=" + categoriaId;
                }
                break;
            case "Tipo":
                if (cmbBuscarTipo.SelectedValue is string tipo)
                {
                    ruta += "?tipo=" + Uri.EscapeDataString(tipo);
                }
                break;
            case "Rango de precio":
                ruta += "?minimo=" + nudMinimo.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)
                      + "&maximo=" + nudMaximo.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                break;
        }

        resultados = await Api.Obtener<List<ProductoDto>>(ruta);
        MostrarResultados();
    }

    private void MostrarResultados()
    {
        grid.DataSource = resultados.Select(p => new
        {
            p.Codigo,
            p.Tipo,
            p.Nombre,
            Categoria = p.CategoriaNombre,
            Precio = p.Precio.ToString("N2"),
            ConImpuesto = p.PrecioConImpuesto.ToString("N2"),
            p.Stock,
            Medida = p.Medida.ToString("0.##") + " " + p.UnidadMedida
        }).ToList();

        ayuda.PonerEncabezados(grid, "Código", "Tipo", "Nombre", "Categoría", "Precio (RD$)", "Con impuesto (RD$)", "Stock", "Medida");
        Limpiar();
    }

    private void CargarSeleccion()
    {
        if (grid.SelectedRows.Count == 0)
        {
            return;
        }

        int indice = grid.SelectedRows[0].Index;
        if (indice < 0 || indice >= resultados.Count)
        {
            return;
        }

        ProductoDto producto = resultados[indice];
        codigoActual = producto.Codigo;
        cmbTipo.SelectedValue = producto.Tipo;
        txtNombre.Text = producto.Nombre;
        cmbCategoria.SelectedValue = producto.CategoriaId;
        ayuda.PonerValor(nudPrecio, producto.Precio);
        ayuda.PonerValor(nudStock, producto.Stock);
        ayuda.PonerValor(nudMedida, producto.Medida);
    }

    private void Limpiar()
    {
        codigoActual = 0;
        txtNombre.Text = "";
        nudPrecio.Value = nudPrecio.Minimum;
        nudStock.Value = 0;
        nudMedida.Value = nudMedida.Minimum;

        if (cmbTipo.Items.Count > 0)
        {
            cmbTipo.SelectedIndex = 0;
        }
        if (cmbCategoria.Items.Count > 0)
        {
            cmbCategoria.SelectedIndex = 0;
        }

        grid.ClearSelection();
        txtNombre.Focus();
    }

    private async Task GuardarAsync()
    {
        if (!(cmbCategoria.SelectedValue is int categoriaId))
        {
            ayuda.MostrarError("Primero cree una categoría y selecciónela.");
            return;
        }

        ProductoDto dto = new ProductoDto();
        dto.Tipo = cmbTipo.SelectedValue as string ?? "";
        dto.Nombre = txtNombre.Text.Trim();
        dto.CategoriaId = categoriaId;
        dto.Precio = nudPrecio.Value;
        dto.Stock = (int)nudStock.Value;
        dto.Medida = nudMedida.Value;

        if (codigoActual == 0)
        {
            await Api.Crear<ProductoDto>("api/productos", dto);
        }
        else
        {
            await Api.Actualizar<ProductoDto>("api/productos/" + codigoActual, dto);
        }

        ayuda.MostrarInfo("Producto guardado correctamente.");
        await BuscarAsync();
    }

    private async Task EliminarAsync()
    {
        if (codigoActual == 0)
        {
            ayuda.MostrarError("Seleccione un producto de la lista.");
            return;
        }

        if (!ayuda.Confirmar("¿Seguro que desea eliminar el producto '" + txtNombre.Text + "'?"))
        {
            return;
        }

        await Api.Eliminar<MensajeDto>("api/productos/" + codigoActual);
        ayuda.MostrarInfo("Producto eliminado.");
        await BuscarAsync();
    }
}
