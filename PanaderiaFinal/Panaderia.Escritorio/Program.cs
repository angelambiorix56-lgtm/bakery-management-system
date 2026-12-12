// =====================================================================
// Angel Liriano
// Proyecto final: Sistema de Gestión para Panadería
// CAPA DE PRESENTACIÓN (Windows Forms): no toca la base de datos; todo lo pide a la API por HTTP.
// =====================================================================

// Windows Forms necesita que la interfaz corra en un hilo "STA", por eso se crea el hilo a mano.
void IniciarAplicacion()
{
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);

    FormConexion conexion = new FormConexion();

    if (conexion.ShowDialog() == DialogResult.OK && conexion.Api != null)
    {
        Application.Run(new FormPrincipal(conexion.Api));
    }
}

Thread hilo = new Thread(IniciarAplicacion);
hilo.SetApartmentState(ApartmentState.STA);
hilo.Start();
hilo.Join();
