// Estado de la API y de su conexión con la base de datos.
public class SaludDto
{
    public string Estado { get; set; } = "";
    public bool BaseDeDatos { get; set; }
    public string Servidor { get; set; } = "";
    public DateTime Fecha { get; set; }
}
