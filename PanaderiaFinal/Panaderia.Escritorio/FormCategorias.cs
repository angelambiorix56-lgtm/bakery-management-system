// Pantalla de categorías: listar, agregar, modificar y eliminar.
// El diseño visual está en FormCategorias.Designer.cs.
public partial class FormCategorias : Form
{
    private Ayuda ayuda = null!;
    private ApiCliente Api = null!;

    private List<CategoriaDto> categorias = new List<CategoriaDto>();
    private int idActual = 0;

    public FormCategorias()
    {
        ayuda = new Ayuda(this);
        InitializeComponent();
    }

    public FormCategorias(ApiCliente api) : this()
    {
        Api = api;
    }

    private async void FormCategorias_Load(object? sender, EventArgs e)
    {
        await ayuda.EjecutarAsync(CargarAsync);
    }

    private void grid_SelectionChanged(object? sender, EventArgs e)
    {
        CargarSeleccion();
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

    private async Task CargarAsync()
    {
        categorias = await Api.Obtener<List<CategoriaDto>>("api/categorias");

        grid.DataSource = categorias.Select(c => new { c.Id, c.Nombre }).ToList();
        ayuda.PonerEncabezados(grid, "Código", "Nombre");
        Limpiar();
    }

    private void CargarSeleccion()
    {
        if (grid.SelectedRows.Count == 0)
        {
            return;
        }

        int indice = grid.SelectedRows[0].Index;
        if (indice < 0 || indice >= categorias.Count)
        {
            return;
        }

        idActual = categorias[indice].Id;
        txtNombre.Text = categorias[indice].Nombre;
    }

    private void Limpiar()
    {
        idActual = 0;
        txtNombre.Text = "";
        grid.ClearSelection();
        txtNombre.Focus();
    }

    private async Task GuardarAsync()
    {
        CategoriaDto dto = new CategoriaDto();
        dto.Nombre = txtNombre.Text.Trim();

        if (idActual == 0)
        {
            await Api.Crear<CategoriaDto>("api/categorias", dto);
        }
        else
        {
            await Api.Actualizar<CategoriaDto>("api/categorias/" + idActual, dto);
        }

        ayuda.MostrarInfo("Categoría guardada correctamente.");
        await CargarAsync();
    }

    private async Task EliminarAsync()
    {
        if (idActual == 0)
        {
            ayuda.MostrarError("Seleccione una categoría de la lista.");
            return;
        }

        if (!ayuda.Confirmar("¿Seguro que desea eliminar la categoría '" + txtNombre.Text + "'?"))
        {
            return;
        }

        await Api.Eliminar<MensajeDto>("api/categorias/" + idActual);
        ayuda.MostrarInfo("Categoría eliminada.");
        await CargarAsync();
    }
}
