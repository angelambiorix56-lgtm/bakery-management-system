// Convierte entre las entidades (objetos del negocio) y los DTO (objetos que viajan por la red).
// SOBRECARGA: el método se llama ADto para cualquier tipo; C# elige la versión según el objeto recibido.
public class Convertidor
{
    public CategoriaDto ADto(Categoria categoria)
    {
        CategoriaDto dto = new CategoriaDto();
        dto.Id = categoria.Id;
        dto.Nombre = categoria.Nombre;
        return dto;
    }

    public ClienteDto ADto(Cliente cliente)
    {
        ClienteDto dto = new ClienteDto();
        dto.Id = cliente.Id;
        dto.Nombre = cliente.Nombre;
        dto.Telefono = cliente.Telefono;
        dto.Email = cliente.Email;
        return dto;
    }

    public ProductoDto ADto(Producto producto)
    {
        ProductoDto dto = new ProductoDto();
        dto.Codigo = producto.Codigo;
        dto.Tipo = producto.Tipo;
        dto.Nombre = producto.Nombre;
        dto.CategoriaId = producto.Categoria.Id;
        dto.CategoriaNombre = producto.Categoria.Nombre;
        dto.Precio = producto.Precio.Monto;
        dto.PrecioConImpuesto = producto.PrecioConImpuesto();
        dto.Stock = producto.Stock;
        dto.Medida = producto.Medida;
        dto.UnidadMedida = producto.UnidadMedida;
        return dto;
    }

    public DetalleVentaDto ADto(DetalleVenta detalle)
    {
        DetalleVentaDto dto = new DetalleVentaDto();
        dto.ProductoCodigo = detalle.ProductoCodigo;
        dto.ProductoNombre = detalle.ProductoNombre;
        dto.Cantidad = detalle.Cantidad;
        dto.PrecioUnitario = detalle.PrecioUnitario;
        dto.Subtotal = detalle.Subtotal;
        return dto;
    }

    public VentaDto ADto(Venta venta)
    {
        VentaDto dto = new VentaDto();
        dto.Id = venta.Id;
        dto.Fecha = venta.Fecha;
        dto.ClienteId = venta.ClienteId;
        dto.ClienteNombre = venta.ClienteNombre;
        dto.Total = venta.Total;
        foreach (DetalleVenta detalle in venta.Detalles)
        {
            dto.Detalles.Add(ADto(detalle));
        }
        return dto;
    }
}
