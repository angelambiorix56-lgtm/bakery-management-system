// DTO de una venta con sus líneas. Si ClienteId es null, es una venta a consumidor final.
public class VentaDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public int? ClienteId { get; set; }
    public string ClienteNombre { get; set; } = "";
    public decimal Total { get; set; }
    public List<DetalleVentaDto> Detalles { get; set; } = new List<DetalleVentaDto>();
}
