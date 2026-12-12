// Ayudante de pantallas: reúne lo que comparten todos los formularios (mensajes y manejo de errores).
// Cada formulario crea uno y lo usa, así los formularios heredan directamente de Form
// y el diseñador de Visual Studio los puede abrir sin problemas.
public class Ayuda
{
    private Form dueno;

    public Ayuda(Form dueno)
    {
        this.dueno = dueno;
    }

    // ---------------------- MENSAJES ---------------------------------
    public void MostrarError(string mensaje)
    {
        MessageBox.Show(dueno, mensaje, "Panadería", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public void MostrarInfo(string mensaje)
    {
        MessageBox.Show(dueno, mensaje, "Panadería", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // SOBRECARGA: pregunta con el título por defecto...
    public bool Confirmar(string pregunta)
    {
        return Confirmar(pregunta, "Confirmar");
    }

    // ...o con un título propio.
    public bool Confirmar(string pregunta, string titulo)
    {
        return MessageBox.Show(dueno, pregunta, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    // Ejecuta una acción y muestra cualquier error en un mensaje, sin que el programa se cierre.
    public async Task EjecutarAsync(Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (ErrorApiException ex)
        {
            MostrarError(ex.Message);
        }
        catch (Exception ex)
        {
            MostrarError("Ocurrió un error inesperado: " + ex.Message);
        }
    }

    // ---------------------- AYUDAS PARA CONTROLES --------------------
    // Pone un valor en un NumericUpDown sin salirse de su rango (evita errores si el dato viene raro).
    public void PonerValor(NumericUpDown numero, decimal valor)
    {
        numero.Value = Math.Min(Math.Max(valor, numero.Minimum), numero.Maximum);
    }

    // Cambia los títulos de las columnas de una tabla.
    public void PonerEncabezados(DataGridView grid, params string[] textos)
    {
        for (int i = 0; i < grid.Columns.Count && i < textos.Length; i++)
        {
            grid.Columns[i].HeaderText = textos[i];
        }
    }
}
