// Primera pantalla: pide la dirección de la API y comprueba que responde y que tiene base de datos.
// Aquí se ve la ARQUITECTURA DISTRIBUIDA: el cliente puede estar en una computadora y la API en otra.
// El diseño visual está en FormConexion.Designer.cs.
public partial class FormConexion : Form
{
    // Cuando la conexión es exitosa, el formulario principal recibe este objeto.
    public ApiCliente? Api { get; private set; }

    public FormConexion()
    {
        InitializeComponent();
    }

    private async void btnConectar_Click(object? sender, EventArgs e)
    {
        await ConectarAsync();
    }

    private async Task ConectarAsync()
    {
        btnConectar.Enabled = false;
        lblEstado.ForeColor = Color.FromArgb(120, 90, 65);
        lblEstado.Text = "Conectando...";

        try
        {
            ApiCliente api = new ApiCliente(txtDireccion.Text);
            SaludDto salud = await api.Obtener<SaludDto>("api/salud");

            if (!salud.BaseDeDatos)
            {
                lblEstado.ForeColor = Color.Firebrick;
                lblEstado.Text = salud.Estado;
                return;
            }

            Api = api;
            DialogResult = DialogResult.OK;
        }
        catch (ErrorApiException ex)
        {
            lblEstado.ForeColor = Color.Firebrick;
            lblEstado.Text = ex.Message;
        }
        catch (UriFormatException)
        {
            lblEstado.ForeColor = Color.Firebrick;
            lblEstado.Text = "La dirección no es válida. Ejemplo: http://localhost:5080";
        }
        finally
        {
            btnConectar.Enabled = true;
        }
    }
}
