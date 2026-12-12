// CLASE ABSTRACTA: define lo que tienen en común todos los productos de la panadería.
// Cada tipo concreto (Pan, Bizcocho, Bebida) hereda de esta clase y completa los miembros abstractos.
public abstract class Producto : Entidad
{
    private string nombre = "";
    private int stock;
    private decimal medida;

    public string Nombre
    {
        get { return nombre; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre del producto es obligatorio.");
            }
            if (value.Trim().Length > 100)
            {
                throw new ArgumentException("El nombre del producto no puede pasar de 100 caracteres.");
            }
            nombre = value.Trim();
        }
    }

    public Categoria Categoria { get; set; }

    public Precio Precio { get; set; }

    public int Stock
    {
        get { return stock; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("El stock no puede ser negativo.");
            }
            stock = value;
        }
    }

    // Medida del producto: gramos en el pan, libras en el bizcocho, mililitros en la bebida.
    public decimal Medida
    {
        get { return medida; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("La medida debe ser mayor que cero.");
            }
            medida = value;
        }
    }

    public int Codigo
    {
        get { return Id; }
    }

    // CONSTRUCTORES SOBRECARGADOS (protegidos: solo las clases hijas pueden llamarlos).
    protected Producto(int id, string nombre, Categoria categoria, Precio precio, int stock, decimal medida) : base(id)
    {
        Nombre = nombre;
        Categoria = categoria;
        Precio = precio;
        Stock = stock;
        Medida = medida;
    }

    protected Producto(string nombre, Categoria categoria, Precio precio, int stock, decimal medida)
        : this(0, nombre, categoria, precio, stock, medida)
    {
    }

    // MIEMBROS ABSTRACTOS: cada clase hija está obligada a definirlos.
    public abstract string Tipo { get; }
    public abstract string UnidadMedida { get; }
    public abstract decimal TasaImpuesto { get; }
    public abstract decimal PorcentajeDescuento(int cantidad);
    public abstract string Describir();

    // Método común que usa los miembros abstractos (POLIMORFISMO: cada tipo calcula distinto).
    public decimal CalcularTotal(int cantidad)
    {
        return Precio.CalcularTotal(cantidad, PorcentajeDescuento(cantidad), TasaImpuesto);
    }

    public decimal PrecioConImpuesto()
    {
        return Math.Round(Precio.Monto * (1m + TasaImpuesto), 2);
    }

    public override void Validar()
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del producto es obligatorio.");
        }
        if (Categoria == null)
        {
            throw new ArgumentException("El producto debe tener una categoría.");
        }
        if (Precio == null)
        {
            throw new ArgumentException("El producto debe tener un precio.");
        }
    }

    public override string ToString()
    {
        return Describir();
    }
}
