// Describe una instrucción SQL que forma parte de una transacción.
public class ComandoSql
{
    public string Sql { get; set; } = "";

    public Dictionary<string, object?> Parametros { get; set; } = new Dictionary<string, object?>();

    // Si no es null, el comando devuelve un número (por ejemplo el Id nuevo) que se guarda con este nombre
    // y queda disponible como parámetro para los comandos siguientes.
    public string? GuardarResultadoComo { get; set; }

    // Si es true y el comando no cambia ninguna fila, la transacción se cancela con el mensaje indicado.
    public bool DebeAfectarFilas { get; set; }

    public string MensajeSiNoAfecta { get; set; } = "";
}
