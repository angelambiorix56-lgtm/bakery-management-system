// Bebida: se mide en mililitros y paga 18 % de impuesto (valor de ejemplo, configurable).
// Descuento de 8 % al llevar seis o más.
public class Bebida : Producto
{
    public Bebida(int id, string nombre, Categoria categoria, Precio precio, int stock, decimal medida)
        : base(id, nombre, categoria, precio, stock, medida)
    {
    }

    public Bebida(string nombre, Categoria categoria, Precio precio, int stock, decimal medida)
        : base(nombre, categoria, precio, stock, medida)
    {
    }

    public override string Tipo
    {
        get { return "Bebida"; }
    }

    public override string UnidadMedida
    {
        get { return "ml"; }
    }

    public override decimal TasaImpuesto
    {
        get { return 0.18m; }
    }

    public override decimal PorcentajeDescuento(int cantidad)
    {
        if (cantidad >= 6)
        {
            return 8m;
        }
        return 0m;
    }

    public override string Describir()
    {
        return Nombre + " (bebida de " + Medida + " ml)";
    }
}
