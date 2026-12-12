// Representa el precio de un producto. Valida que el monto sea mayor que cero.
public class Precio
{
    private decimal monto;

    public decimal Monto
    {
        get { return monto; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("El precio debe ser mayor que cero.");
            }
            if (value > 99999999m)
            {
                throw new ArgumentException("El precio es demasiado alto.");
            }
            monto = Math.Round(value, 2);
        }
    }

    public string Moneda { get; private set; }

    // CONSTRUCTORES SOBRECARGADOS: con moneda por defecto o con moneda indicada.
    public Precio(decimal monto) : this(monto, "RD$")
    {
    }

    public Precio(decimal monto, string moneda)
    {
        Monto = monto;
        Moneda = moneda;
    }

    // SOBRECARGA DE MÉTODOS: tres formas de calcular el total, de la más simple a la más completa.
    public decimal CalcularTotal(int cantidad)
    {
        return CalcularTotal(cantidad, 0m, 0m);
    }

    public decimal CalcularTotal(int cantidad, decimal porcentajeDescuento)
    {
        return CalcularTotal(cantidad, porcentajeDescuento, 0m);
    }

    public decimal CalcularTotal(int cantidad, decimal porcentajeDescuento, decimal tasaImpuesto)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentException("La cantidad debe ser mayor que cero.");
        }
        if (porcentajeDescuento < 0 || porcentajeDescuento > 100)
        {
            throw new ArgumentException("El descuento debe estar entre 0 y 100.");
        }
        if (tasaImpuesto < 0)
        {
            throw new ArgumentException("La tasa de impuesto no puede ser negativa.");
        }

        decimal subtotal = monto * cantidad;
        decimal descuento = subtotal * porcentajeDescuento / 100m;
        decimal baseImponible = subtotal - descuento;
        return Math.Round(baseImponible * (1m + tasaImpuesto), 2);
    }

    public override string ToString()
    {
        return Moneda + " " + monto.ToString("N2");
    }
}
