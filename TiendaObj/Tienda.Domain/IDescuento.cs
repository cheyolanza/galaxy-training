using System;

namespace Tienda.Domain;

public interface IDescuento
{
    decimal Calcular(decimal total);

}

public class SinDescuento : IDescuento
{
    public decimal Calcular(decimal total) => 0m;
}

public class DescuentoDiezPorciento : IDescuento
{
    public decimal Calcular(decimal total) => total * 0.1m;
}
