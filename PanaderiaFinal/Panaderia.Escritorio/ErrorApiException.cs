// Error que muestra el cliente cuando la API responde con un problema o no se puede contactar.
public class ErrorApiException : Exception
{
    public ErrorApiException(string mensaje) : base(mensaje)
    {
    }
}
