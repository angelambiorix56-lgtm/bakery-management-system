// Fábrica: decide qué clase concreta crear (Pan, Bizcocho o Bebida) según el tipo.
// Así el resto del sistema no necesita conocer cada clase hija.
public class ProductoFabrica
{
    public Producto Crear(string tipo, int id, string nombre, Categoria categoria, Precio precio, int stock, decimal medida)
    {
        switch (tipo.Trim().ToLower())
        {
            case "pan":
                return new Pan(id, nombre, categoria, precio, stock, medida);
            case "bizcocho":
                return new Bizcocho(id, nombre, categoria, precio, stock, medida);
            case "bebida":
                return new Bebida(id, nombre, categoria, precio, stock, medida);
            default:
                throw new ArgumentException("Tipo de producto no válido: '" + tipo + "'. Use Pan, Bizcocho o Bebida.");
        }
    }

    // SOBRECARGA: para productos nuevos que todavía no tienen código.
    public Producto Crear(string tipo, string nombre, Categoria categoria, Precio precio, int stock, decimal medida)
    {
        return Crear(tipo, 0, nombre, categoria, precio, stock, medida);
    }

    public List<string> TiposDisponibles()
    {
        return new List<string> { "Pan", "Bizcocho", "Bebida" };
    }

    // Devuelve la unidad de medida de un tipo usando un producto de muestra,
    // para que la unidad esté definida en un solo lugar: la clase hija.
    public string UnidadDe(string tipo)
    {
        Producto muestra = Crear(tipo, "Muestra", new Categoria("Muestra"), new Precio(1m), 0, 1m);
        return muestra.UnidadMedida;
    }
}
