using System;

namespace Tienda.Domain;

public record LineaPedido (string Nombre, decimal Precio, int Cantidad)
{
    public decimal SubTotal => Precio * Cantidad;

}
