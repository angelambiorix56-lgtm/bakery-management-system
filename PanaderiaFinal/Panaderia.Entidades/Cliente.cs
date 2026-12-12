// Cliente de la panadería. El teléfono y el correo son opcionales.
public class Cliente : Entidad
{
    private string nombre = "";
    private string telefono = "";
    private string email = "";

    public string Nombre
    {
        get { return nombre; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre del cliente es obligatorio.");
            }
            if (value.Trim().Length > 100)
            {
                throw new ArgumentException("El nombre del cliente no puede pasar de 100 caracteres.");
            }
            nombre = value.Trim();
        }
    }

    public string Telefono
    {
        get { return telefono; }
        set
        {
            string limpio = (value ?? "").Trim();
            if (limpio.Length > 20)
            {
                throw new ArgumentException("El teléfono no puede pasar de 20 caracteres.");
            }
            foreach (char letra in limpio)
            {
                if (!char.IsDigit(letra) && letra != ' ' && letra != '-' && letra != '(' && letra != ')' && letra != '+')
                {
                    throw new ArgumentException("El teléfono solo puede tener números, espacios, guiones, paréntesis y +.");
                }
            }
            telefono = limpio;
        }
    }

    public string Email
    {
        get { return email; }
        set
        {
            string limpio = (value ?? "").Trim();
            if (limpio.Length > 100)
            {
                throw new ArgumentException("El correo no puede pasar de 100 caracteres.");
            }
            if (limpio.Length > 0)
            {
                int arroba = limpio.IndexOf('@');
                bool tienePunto = arroba >= 1 && limpio.IndexOf('.', arroba + 2) > 0 && !limpio.EndsWith(".");
                if (!tienePunto)
                {
                    throw new ArgumentException("El correo no tiene un formato válido.");
                }
            }
            email = limpio;
        }
    }

    // CONSTRUCTORES SOBRECARGADOS: completo, sin código, o solo con el nombre.
    public Cliente(int id, string nombre, string telefono, string email) : base(id)
    {
        Nombre = nombre;
        Telefono = telefono;
        Email = email;
    }

    public Cliente(string nombre, string telefono, string email) : this(0, nombre, telefono, email)
    {
    }

    public Cliente(string nombre) : this(0, nombre, "", "")
    {
    }

    public override void Validar()
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del cliente es obligatorio.");
        }
    }

    public override string ToString()
    {
        return nombre;
    }
}
