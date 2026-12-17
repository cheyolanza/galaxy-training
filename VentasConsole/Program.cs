using Tienda.Domain;

Console.WriteLine("+++ Ventas +++");

int stock = 10;
Producto producto = new("Producto general", 25m);
Pedido pedido = new();
IDescuento descuento = new SinDescuento();
decimal total = 0m;
string? opcion = null;

List<int> ventas = new();


do {
    Console.WriteLine("1. Ventas \n2. Resumen \n3. Historial \n4. Exportar \n5. Leer Reporte\n0. Salir");
    opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1" : // ventas
            Console.Write("Cantidad:");
            if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <=0 || cantidad> stock)
            {
                Console.WriteLine("Cantidad invalida o sin stock");
                break;
            }
            stock -= cantidad;
            for (int i = 0; i < cantidad; i++)
            {
                pedido.Agregar(producto);
            }
            total = pedido.Total(descuento);
            ventas.Add(cantidad);
            Console.WriteLine ("Venta Registrada");
            break;

        case "2": //resumen
            Console.WriteLine($"Stock: {stock}");
            Console.WriteLine($"Total: {total:F2}");
            break;

        case "3": // historial

            foreach(int venta in ventas)
            {
                Console.WriteLine($"Venta: {venta} unidades");
            }

            Console.WriteLine($"Operaciones: {ventas.Count}");
            break;

        case "4": //exportar


            using (StreamWriter writer = new("exportar.txt"))
            {
                foreach(int venta in ventas)
                {
                    writer.WriteLine($"Cantidad: {venta} unidades");
                }
                writer.WriteLine($"Total: {total:F2}");
            }
            //File.WriteAllLines(fileExportar, ventas.Select(venta => venta.ToString()));

            break;

        case "0":
        case null:
            Console.WriteLine("Opcion invalida.");
            break;
    }
}while(opcion is not null && opcion != "0"); 


Console.WriteLine("====Programacion Orientada a Objetos ====");
var pedidoObj = new Pedido();
pedidoObj.Agregar(new Producto("Teclado",120m),2);
pedidoObj.Agregar(new Producto("Monitor",200m),5);
pedidoObj.Agregar(new Producto("Mouse",80m),0);

Console.WriteLine(pedidoObj.Total(new SinDescuento()));
Console.WriteLine(pedidoObj.Total(new DescuentoDiezPorciento()));