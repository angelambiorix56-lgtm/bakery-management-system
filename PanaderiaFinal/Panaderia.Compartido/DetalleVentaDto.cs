// DTO de una línea de venta.
public class DetalleVentaDto
{
    public int ProductoCodigo { get; set; }
    public string ProductoNombre { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
