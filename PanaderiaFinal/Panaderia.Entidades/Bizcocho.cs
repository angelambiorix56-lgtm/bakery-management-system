// Bizcocho: se mide en libras y paga 18 % de impuesto (valor de ejemplo, configurable).
// Descuento de 5 % al llevar tres o más.
public class Bizcocho : Producto
{
    public Bizcocho(int id, string nombre, Categoria categoria, Precio precio, int stock, decimal medida)
        : base(id, nombre, categoria, precio, stock, medida)
    {
    }

    public Bizcocho(string nombre, Categoria categoria, Precio precio, int stock, decimal medida)
        : base(nombre, categoria, precio, stock, medida)
    {
    }

    public override string Tipo
    {
        get { return "Bizcocho"; }
    }

    public override string UnidadMedida
    {
        get { return "lb"; }
    }

    public override decimal TasaImpuesto
    {
        get { return 0.18m; }
    }

    public override decimal PorcentajeDescuento(int cantidad)
    {
        if (cantidad >= 3)
        {
            return 5m;
        }
        return 0m;
    }

    public override string Describir()
    {
        return Nombre + " (bizcocho de " + Medida + " lb)";
    }
}
