// Venta de la panadería: tiene un cliente (opcional) y una o más líneas.
public class Venta : Entidad
{
    private List<DetalleVenta> detalles = new List<DetalleVenta>();

    public DateTime Fecha { get; private set; }
    public int? ClienteId { get; private set; }
    public string ClienteNombre { get; set; } = "";
    public decimal Total { get; private set; }

    public IReadOnlyList<DetalleVenta> Detalles
    {
        get { return detalles; }
    }

    // CONSTRUCTORES SOBRECARGADOS: venta nueva, o venta leída de la base de datos.
    public Venta(int? clienteId) : base(0)
    {
        ClienteId = clienteId;
        Fecha = DateTime.Now;
        if (!clienteId.HasValue)
        {
            ClienteNombre = "Consumidor final";
        }
    }

    public Venta(int id, DateTime fecha, int? clienteId, string clienteNombre, decimal total) : base(id)
    {
        Fecha = fecha;
        ClienteId = clienteId;
        ClienteNombre = clienteNombre;
        Total = total;
    }

    // SOBRECARGA: agregar una línea a partir de un producto (valida el stock)...
    public void AgregarDetalle(Producto producto, int cantidad)
    {
        if (producto.Stock < cantidad)
        {
            throw new InvalidOperationException("Stock insuficiente de " + producto.Nombre + ": hay " + producto.Stock + " disponible(s).");
        }
        AgregarDetalle(new DetalleVenta(producto, cantidad));
    }

    // ...o a partir de una línea ya armada (por ejemplo, al leer el historial).
    public void AgregarDetalle(DetalleVenta detalle)
    {
        foreach (DetalleVenta existente in detalles)
        {
            if (existente.ProductoCodigo == detalle.ProductoCodigo)
            {
                throw new InvalidOperationException("El producto " + detalle.ProductoNombre + " ya está en la venta.");
            }
        }
        detalles.Add(detalle);
        Total = detalles.Sum(d => d.Subtotal);
    }

    public override void Validar()
    {
        if (detalles.Count == 0)
        {
            throw new ArgumentException("La venta debe tener al menos un producto.");
        }
    }
}
