// Pantalla de clientes: buscar, agregar, modificar y eliminar.
// El diseño visual está en FormClientes.Designer.cs.
public partial class FormClientes : Form
{
    private Ayuda ayuda = null!;
    private ApiCliente Api = null!;

    private List<ClienteDto> clientes = new List<ClienteDto>();
    private int idActual = 0;

    public FormClientes()
    {
        ayuda = new Ayuda(this);
        InitializeComponent();
    }

    public FormClientes(ApiCliente api) : this()
    {
        Api = api;
    }

    private async void FormClientes_Load(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(VerTodosAsync);
    }

    private void grid_SelectionChanged(object? sender, EventArgs e)
    {
        CargarSeleccion();
    }

    private async void btnBuscar_Click(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(BuscarAsync);
    }

    private async void btnVerTodos_Click(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(VerTodosAsync);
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

    private async Task VerTodosAsync()
    {
        txtBuscar.Text = "";
        await BuscarAsync();
    }

    private async Task BuscarAsync()
    {
        string ruta = "api/clientes";
        string texto = txtBuscar.Text.Trim();
        if (texto != "")
        {
            ruta += "?texto=" + Uri.EscapeDataString(texto);
        }

        clientes = await Api.Obtener<List<ClienteDto>>(ruta);

        grid.DataSource = clientes.Select(c => new { c.Id, c.Nombre, c.Telefono, c.Email }).ToList();
        ayuda.PonerEncabezados(grid, "Código", "Nombre", "Teléfono", "Correo");
        Limpiar();
    }

    private void CargarSeleccion()
    {
        if (grid.SelectedRows.Count == 0)
        {
            return;
        }

        int indice = grid.SelectedRows[0].Index;
        if (indice < 0 || indice >= clientes.Count)
        {
            return;
        }

        ClienteDto cliente = clientes[indice];
        idActual = cliente.Id;
        txtNombre.Text = cliente.Nombre;
        txtTelefono.Text = cliente.Telefono;
        txtEmail.Text = cliente.Email;
    }

    private void Limpiar()
    {
        idActual = 0;
        txtNombre.Text = "";
        txtTelefono.Text = "";
        txtEmail.Text = "";
        grid.ClearSelection();
        txtNombre.Focus();
    }

    private async Task GuardarAsync()
    {
        ClienteDto dto = new ClienteDto();
        dto.Nombre = txtNombre.Text.Trim();
        dto.Telefono = txtTelefono.Text.Trim();
        dto.Email = txtEmail.Text.Trim();

        if (idActual == 0)
        {
            await Api.Crear<ClienteDto>("api/clientes", dto);
        }
        else
        {
            await Api.Actualizar<ClienteDto>("api/clientes/" + idActual, dto);
        }

        ayuda.MostrarInfo("Cliente guardado correctamente.");
        await BuscarAsync();
    }

    private async Task EliminarAsync()
    {
        if (idActual == 0)
        {
            ayuda.MostrarError("Seleccione un cliente de la lista.");
            return;
        }

        if (!ayuda.Confirmar("¿Seguro que desea eliminar al cliente '" + txtNombre.Text + "'?"))
        {
            return;
        }

        await Api.Eliminar<MensajeDto>("api/clientes/" + idActual);
        ayuda.MostrarInfo("Cliente eliminado.");
        await BuscarAsync();
    }
}
