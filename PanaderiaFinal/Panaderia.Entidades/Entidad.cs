// CLASE ABSTRACTA: base de todas las entidades que se guardan en la base de datos.
// No se puede crear un objeto "Entidad" directamente; solo sirve para que otras clases hereden de ella.
public abstract class Entidad
{
    public int Id { get; protected set; }

    protected Entidad(int id)
    {
        Id = id;
    }

    // MÉTODO ABSTRACTO: cada entidad define sus propias reglas de validación.
    public abstract void Validar();

    // Se usa después de insertar en la base de datos, cuando ya se conoce el Id generado.
    public void AsignarId(int id)
    {
        Id = id;
    }
}
