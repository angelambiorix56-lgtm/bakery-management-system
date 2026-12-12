// Una línea de la venta. Guarda una "foto" del nombre y del precio del producto en el momento de vender,
// para que el historial no cambie si luego se modifica el producto.
public class DetalleVenta
{
    public int ProductoCodigo { get; private set; }
    public string ProductoNombre { get; private set; }
    public int Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public decimal Subtotal { get; private set; }

    // CONSTRUCTORES SOBRECARGADOS: con todos los datos (al leer de la base) o a partir de un producto.
    public DetalleVenta(int productoCodigo, string productoNombre, int cantidad, decimal precioUnitario, decimal subtotal)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentException("La cantidad debe ser mayor que cero.");
        }
        ProductoCodigo = productoCodigo;
        ProductoNombre = productoNombre;
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
        Subtotal = subtotal;
    }

    public DetalleVenta(Producto producto, int cantidad)
        : this(producto.Id, producto.Nombre, cantidad, producto.Precio.Monto, producto.CalcularTotal(cantidad))
    {
    }
}
