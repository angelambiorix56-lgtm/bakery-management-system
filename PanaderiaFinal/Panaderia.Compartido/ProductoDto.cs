// DTO de un producto. El campo Tipo indica la clase concreta: Pan, Bizcocho o Bebida.
public class ProductoDto
{
    public int Codigo { get; set; }
    public string Tipo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public int CategoriaId { get; set; }
    public string CategoriaNombre { get; set; } = "";
    public decimal Precio { get; set; }
    public decimal PrecioConImpuesto { get; set; }
    public int Stock { get; set; }
    public decimal Medida { get; set; }
    public string UnidadMedida { get; set; } = "";
}
