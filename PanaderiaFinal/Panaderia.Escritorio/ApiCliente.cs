// CAPA DE ACCESO A LA API: es la única clase del cliente que conoce HTTP y JSON.
// Los formularios solo le piden datos con Obtener/Crear/Actualizar/Eliminar y reciben DTO.
//
// OPTIMIZACIÓN: se crea UN solo HttpClient por conexión y se reutiliza en todas las peticiones
// (crear uno por petición agota los puertos del sistema y es más lento).
public class ApiCliente
{
    private HttpClient http;
    private System.Text.Json.JsonSerializerOptions opciones;

    public string Direccion { get; private set; }

    public ApiCliente(string direccion)
    {
        Direccion = direccion.Trim().TrimEnd('/');

        http = new HttpClient();
        http.BaseAddress = new Uri(Direccion + "/");
        http.Timeout = TimeSpan.FromSeconds(20);

        // La API envía los nombres en camelCase (nombre); aquí se ignoran las mayúsculas al leer.
        opciones = new System.Text.Json.JsonSerializerOptions();
        opciones.PropertyNameCaseInsensitive = true;
    }

    public async Task<T> Obtener<T>(string ruta)
    {
        return await Pedir<T>(HttpMethod.Get, ruta, null);
    }

    public async Task<T> Crear<T>(string ruta, object cuerpo)
    {
        return await Pedir<T>(HttpMethod.Post, ruta, cuerpo);
    }

    public async Task<T> Actualizar<T>(string ruta, object cuerpo)
    {
        return await Pedir<T>(HttpMethod.Put, ruta, cuerpo);
    }

    public async Task<T> Eliminar<T>(string ruta)
    {
        return await Pedir<T>(HttpMethod.Delete, ruta, null);
    }

    private async Task<T> Pedir<T>(HttpMethod metodo, string ruta, object? cuerpo)
    {
        HttpRequestMessage peticion = new HttpRequestMessage(metodo, ruta);

        if (cuerpo != null)
        {
            string json = System.Text.Json.JsonSerializer.Serialize(cuerpo, opciones);
            peticion.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        }

        HttpResponseMessage respuesta;

        try
        {
            respuesta = await http.SendAsync(peticion);
        }
        catch (HttpRequestException)
        {
            throw new ErrorApiException("No se pudo comunicar con el servidor (" + Direccion + "). Verifique que la API esté encendida y que la dirección sea correcta.");
        }
        catch (TaskCanceledException)
        {
            throw new ErrorApiException("El servidor tardó demasiado en responder.");
        }

        string texto = await respuesta.Content.ReadAsStringAsync();
        int codigo = (int)respuesta.StatusCode;
        bool exito = respuesta.IsSuccessStatusCode;
        respuesta.Dispose();
        peticion.Dispose();

        if (!exito)
        {
            throw new ErrorApiException(ExtraerError(texto, codigo));
        }

        T? resultado;

        try
        {
            resultado = System.Text.Json.JsonSerializer.Deserialize<T>(texto, opciones);
        }
        catch (System.Text.Json.JsonException)
        {
            throw new ErrorApiException("La respuesta del servidor no tiene el formato esperado.");
        }

        if (resultado == null)
        {
            throw new ErrorApiException("El servidor devolvió una respuesta vacía.");
        }

        return resultado;
    }

    // Lee el mensaje de error que envía la API ({ "error": "..." }).
    private string ExtraerError(string texto, int codigo)
    {
        try
        {
            ErrorDto? error = System.Text.Json.JsonSerializer.Deserialize<ErrorDto>(texto, opciones);
            if (error != null && error.Error != "")
            {
                return error.Error;
            }
        }
        catch (System.Text.Json.JsonException)
        {
            // Si no es JSON, se usa el mensaje general de abajo.
        }

        return "El servidor respondió con un error (código " + codigo + ").";
    }
}
