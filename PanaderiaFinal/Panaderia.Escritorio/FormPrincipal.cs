// Pantalla principal: menú con los módulos del sistema.
// El diseño visual está en FormPrincipal.Designer.cs.
public partial class FormPrincipal : Form
{
    private Ayuda ayuda = null!;
    private ApiCliente Api = null!;

    // Constructor sin parámetros: lo usa el diseñador de Visual Studio para mostrar la pantalla.
    public FormPrincipal()
    {
        ayuda = new Ayuda(this);
        InitializeComponent();
    }

    // Constructor que usa el programa: recibe la conexión ya comprobada y la encadena al anterior con this().
    public FormPrincipal(ApiCliente api) : this()
    {
        Api = api;
        tsEstado.Text = "Conectado a la API: " + api.Direccion;
    }

    private void btnProductos_Click(object? sender, EventArgs e)
    {
        FormProductos formulario = new FormProductos(Api);
        formulario.ShowDialog(this);
        formulario.Dispose();
    }

    private void btnCategorias_Click(object? sender, EventArgs e)
    {
        FormCategorias formulario = new FormCategorias(Api);
        formulario.ShowDialog(this);
        formulario.Dispose();
    }

    private void btnClientes_Click(object? sender, EventArgs e)
    {
        FormClientes formulario = new FormClientes(Api);
        formulario.ShowDialog(this);
        formulario.Dispose();
    }

    private void btnVentas_Click(object? sender, EventArgs e)
    {
        FormVentas formulario = new FormVentas(Api);
        formulario.ShowDialog(this);
        formulario.Dispose();
    }

    private void btnSalir_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
