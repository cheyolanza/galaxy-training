namespace Tienda.Domain;

public class Producto
{
    public string Nombre {get;}

    public decimal Precio {get; private set;}

    public Producto(string Nombre, decimal Precio)
    {
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            throw new ArgumentException("Nombre requerido.");
        }
        this.Nombre = Nombre;
        CambiarPrecio(Precio);
    }

    public void CambiarPrecio(decimal Precio)
    {
        if (Precio <= 0 ) throw new ArgumentException("Precio Invalido.");
        this.Precio = Precio;
    }

}
