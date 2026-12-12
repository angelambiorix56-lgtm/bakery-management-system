// CAPA DE NEGOCIO: informa si la API y la base de datos están funcionando.
public class SaludServicio
{
    private ConexionBD conexion;

    public SaludServicio(ConexionBD conexion)
    {
        this.conexion = conexion;
    }

    public SaludDto Consultar()
    {
        SaludDto salud = new SaludDto();
        salud.Servidor = Environment.MachineName;
        salud.Fecha = DateTime.Now;

        try
        {
            conexion.Probar();
            salud.BaseDeDatos = true;
            salud.Estado = "En línea";
        }
        catch (Exception ex)
        {
            salud.BaseDeDatos = false;
            salud.Estado = "La API responde, pero no logra conectar con la base de datos: " + (ex.InnerException?.Message ?? ex.Message);
        }

        return salud;
    }
}
