// Categoría de productos de la panadería (Panes, Bizcochos, Bebidas...).
public class Categoria : Entidad
{
    private string nombre = "";

    public string Nombre
    {
        get { return nombre; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre de la categoría es obligatorio.");
            }
            if (value.Trim().Length > 50)
            {
                throw new ArgumentException("El nombre de la categoría no puede pasar de 50 caracteres.");
            }
            nombre = value.Trim();
        }
    }

    // CONSTRUCTORES SOBRECARGADOS
    public Categoria(int id, string nombre) : base(id)
    {
        Nombre = nombre;
    }

    public Categoria(string nombre) : this(0, nombre)
    {
    }

    public override void Validar()
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre de la categoría es obligatorio.");
        }
    }

    public override string ToString()
    {
        return Id + ". " + nombre;
    }
}
