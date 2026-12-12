// Error propio del sistema para fallas de la base de datos.
// Así las capas superiores no necesitan conocer SQL Server.
public class ErrorDeBaseDeDatosException : Exception
{
    public ErrorDeBaseDeDatosException(string mensaje, Exception causa) : base(mensaje, causa)
    {
    }
}
