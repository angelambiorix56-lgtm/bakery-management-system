// Única clase del sistema que habla directamente con SQL Server.
// Las demás clases de la capa de datos le piden que ejecute las consultas.
//
// OPTIMIZACIÓN:
//  - Cada operación abre la conexión lo más tarde posible y la cierra al terminar (finally).
//    SqlClient usa un "pool" de conexiones, así que reabrir es barato.
//  - Todas las consultas usan parámetros (@nombre), lo que evita inyección SQL y deja que SQL Server reutilice el plan.
public class ConexionBD
{
    private string cadenaDeConexion;

    public ConexionBD(string cadenaDeConexion)
    {
        if (string.IsNullOrWhiteSpace(cadenaDeConexion))
        {
            throw new ArgumentException("Falta la cadena de conexión 'PanaderiaDB' en appsettings.json.");
        }
        this.cadenaDeConexion = cadenaDeConexion;
    }

    // Abre y cierra una conexión para comprobar que la base de datos responde.
    public void Probar()
    {
        Microsoft.Data.SqlClient.SqlConnection conexion = new Microsoft.Data.SqlClient.SqlConnection(cadenaDeConexion);

        try
        {
            conexion.Open();
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            throw TraducirError(ex);
        }
        finally
        {
            conexion.Close();
        }
    }

    // Ejecuta un SELECT y devuelve las filas. Cada fila es un arreglo con sus columnas.
    public List<object[]> Consultar(string sql, Dictionary<string, object?> parametros)
    {
        List<object[]> filas = new List<object[]>();
        Microsoft.Data.SqlClient.SqlConnection conexion = new Microsoft.Data.SqlClient.SqlConnection(cadenaDeConexion);

        try
        {
            conexion.Open();
            Microsoft.Data.SqlClient.SqlCommand comando = CrearComando(conexion, sql, parametros);
            Microsoft.Data.SqlClient.SqlDataReader lector = comando.ExecuteReader();

            try
            {
                while (lector.Read())
                {
                    object[] fila = new object[lector.FieldCount];
                    lector.GetValues(fila);
                    filas.Add(fila);
                }
            }
            finally
            {
                lector.Close();
            }
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            throw TraducirError(ex);
        }
        finally
        {
            conexion.Close();
        }

        return filas;
    }

    // Ejecuta un INSERT, UPDATE o DELETE y devuelve cuántas filas cambiaron.
    public int Ejecutar(string sql, Dictionary<string, object?> parametros)
    {
        Microsoft.Data.SqlClient.SqlConnection conexion = new Microsoft.Data.SqlClient.SqlConnection(cadenaDeConexion);

        try
        {
            conexion.Open();
            Microsoft.Data.SqlClient.SqlCommand comando = CrearComando(conexion, sql, parametros);
            return comando.ExecuteNonQuery();
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            throw TraducirError(ex);
        }
        finally
        {
            conexion.Close();
        }
    }

    // Ejecuta una consulta que devuelve un solo número (un conteo o el Id recién creado).
    public int EjecutarNumero(string sql, Dictionary<string, object?> parametros)
    {
        Microsoft.Data.SqlClient.SqlConnection conexion = new Microsoft.Data.SqlClient.SqlConnection(cadenaDeConexion);

        try
        {
            conexion.Open();
            Microsoft.Data.SqlClient.SqlCommand comando = CrearComando(conexion, sql, parametros);
            return Convert.ToInt32(comando.ExecuteScalar());
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            throw TraducirError(ex);
        }
        finally
        {
            conexion.Close();
        }
    }

    // Ejecuta varios comandos como una sola unidad: o se guardan todos, o no se guarda ninguno.
    // Devuelve los resultados guardados con GuardarResultadoComo.
    public Dictionary<string, int> EjecutarTransaccion(List<ComandoSql> comandos)
    {
        Dictionary<string, int> resultados = new Dictionary<string, int>();
        Microsoft.Data.SqlClient.SqlConnection conexion = new Microsoft.Data.SqlClient.SqlConnection(cadenaDeConexion);

        try
        {
            conexion.Open();
            Microsoft.Data.SqlClient.SqlTransaction transaccion = conexion.BeginTransaction();

            try
            {
                foreach (ComandoSql c in comandos)
                {
                    Microsoft.Data.SqlClient.SqlCommand comando = CrearComando(conexion, c.Sql, c.Parametros);
                    comando.Transaction = transaccion;

                    // Agrega los resultados anteriores (por ejemplo @ventaId) si este comando los usa.
                    foreach (KeyValuePair<string, int> anterior in resultados)
                    {
                        if (c.Sql.Contains(anterior.Key) && !c.Parametros.ContainsKey(anterior.Key))
                        {
                            comando.Parameters.AddWithValue(anterior.Key, anterior.Value);
                        }
                    }

                    if (c.GuardarResultadoComo != null)
                    {
                        resultados[c.GuardarResultadoComo] = Convert.ToInt32(comando.ExecuteScalar());
                    }
                    else
                    {
                        int filas = comando.ExecuteNonQuery();
                        if (c.DebeAfectarFilas && filas == 0)
                        {
                            throw new InvalidOperationException(c.MensajeSiNoAfecta);
                        }
                    }
                }

                transaccion.Commit();
            }
            catch (Exception)
            {
                RevertirSinFallar(transaccion);
                throw;
            }
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            throw TraducirError(ex);
        }
        finally
        {
            conexion.Close();
        }

        return resultados;
    }

    // Arma el comando y le agrega los parámetros (@nombre, @codigo, etc.). Un null se guarda como NULL.
    private Microsoft.Data.SqlClient.SqlCommand CrearComando(
        Microsoft.Data.SqlClient.SqlConnection conexion, string sql, Dictionary<string, object?> parametros)
    {
        Microsoft.Data.SqlClient.SqlCommand comando = new Microsoft.Data.SqlClient.SqlCommand(sql, conexion);

        foreach (KeyValuePair<string, object?> parametro in parametros)
        {
            comando.Parameters.AddWithValue(parametro.Key, parametro.Value ?? DBNull.Value);
        }

        return comando;
    }

    private void RevertirSinFallar(Microsoft.Data.SqlClient.SqlTransaction transaccion)
    {
        try
        {
            transaccion.Rollback();
        }
        catch (Exception)
        {
            // Si la reversión falla, se conserva el error original.
        }
    }

    // Convierte los errores de SQL Server en errores propios del sistema, con mensajes entendibles.
    private Exception TraducirError(Microsoft.Data.SqlClient.SqlException ex)
    {
        if (ex.Number == 547)
        {
            return new InvalidOperationException("No se puede completar la operación porque el registro está relacionado con otros datos (por ejemplo, productos o ventas).");
        }
        if (ex.Number == 2627 || ex.Number == 2601)
        {
            return new InvalidOperationException("Ya existe un registro con esos datos.");
        }
        return new ErrorDeBaseDeDatosException("Error de acceso a la base de datos.", ex);
    }
}
