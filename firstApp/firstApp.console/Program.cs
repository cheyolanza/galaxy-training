Console.WriteLine("Hola, Mundo! Jose Miguel");

string producto = "Teclado";
int cantidad = 2;
decimal precio = 80.00m;
decimal total = precio * cantidad;
Console.WriteLine($"Precio del {producto} es un Total: S/ {total:F2}");
Console.WriteLine("==============");

int unidades = 2;
decimal unidadesDec = unidades;

int entero = (int) 3.9m;
Console.WriteLine($"Entero: {entero}");

Console.WriteLine("==============");

string? alias = Console.ReadLine();
int? stock = null;
string etiqueta = alias ?? "Sin alias";
int longitud = alias?.Length ?? 0 ;
int unidades2 = stock ?? 0;
Console.WriteLine($"Unidades {longitud}");

// el ! le dice al compilador q evite el warning


