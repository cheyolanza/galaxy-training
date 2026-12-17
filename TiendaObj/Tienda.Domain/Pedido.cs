using System;
using System.ComponentModel;

namespace Tienda.Domain;

public class Pedido
{
    private readonly List<LineaPedido> _lineas = new();

    public void Agregar(Producto producto) => Agregar(producto, 1);

    public void Agregar(Producto producto, int cantidad)
    {
        if (cantidad <= 0) throw new ArgumentException("Cantidad Invalida.");

        _lineas.Add(new LineaPedido(producto.Nombre, producto.Precio, cantidad));
    }

    public decimal Total(IDescuento descuento)
    {
        if(_lineas.Count == 0) throw new InvalidOperationException("El pedidio tiene :" + _lineas.Count());
        
        decimal subtotal = 0;
        foreach(var linea in _lineas)
        {
            subtotal += linea.SubTotal;
        }   

        decimal monto = descuento.Calcular(subtotal);
        if(monto<0 || monto > subtotal) throw new InvalidOperationException("Descuento Invalido.");

        return subtotal - monto;
    }
}
