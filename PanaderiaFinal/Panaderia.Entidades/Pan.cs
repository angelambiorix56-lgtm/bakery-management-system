// Pan: se mide en gramos por unidad y no paga impuesto (valor de ejemplo, configurable).
// Descuento de 10 % al llevar una docena o más.
public class Pan : Producto
{
    public Pan(int id, string nombre, Categoria categoria, Precio precio, int stock, decimal medida)
        : base(id, nombre, categoria, precio, stock, medida)
    {
    }

    public Pan(string nombre, Categoria categoria, Precio precio, int stock, decimal medida)
        : base(nombre, categoria, precio, stock, medida)
    {
    }

    public override string Tipo
    {
        get { return "Pan"; }
    }

    public override string UnidadMedida
    {
        get { return "g"; }
    }

    public override decimal TasaImpuesto
    {
        get { return 0m; }
    }

    public override decimal PorcentajeDescuento(int cantidad)
    {
        if (cantidad >= 12)
        {
            return 10m;
        }
        return 0m;
    }

    public override string Describir()
    {
        return Nombre + " (pan de " + Medida + " g por unidad)";
    }
}
