// CLASE ABSTRACTA para todos los controladores: traduce los errores del sistema a respuestas HTTP,
// así cada controlador no repite los try/catch.
//   ArgumentException            -> 400 (datos inválidos)
//   KeyNotFoundException         -> 404 (no existe)
//   InvalidOperationException    -> 409 (regla de negocio, duplicado o stock)
//   ErrorDeBaseDeDatosException  -> 500 (falla de la base de datos)
public abstract class ControladorBase : ControllerBase
{
    protected IActionResult Ejecutar(Func<object> accion)
    {
        try
        {
            return Ok(accion());
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(Error(ex.Message));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(Error(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(Error(ex.Message));
        }
        catch (ErrorDeBaseDeDatosException ex)
        {
            Console.Error.WriteLine(ex.ToString());
            return StatusCode(500, Error(ex.Message + " Revise que SQL Server esté encendido."));
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.ToString());
            return StatusCode(500, Error("Ocurrió un error inesperado en el servidor."));
        }
    }

    protected MensajeDto Mensaje(string texto)
    {
        MensajeDto mensaje = new MensajeDto();
        mensaje.Mensaje = texto;
        return mensaje;
    }

    private ErrorDto Error(string texto)
    {
        ErrorDto error = new ErrorDto();
        error.Error = texto;
        return error;
    }
}
