using Practica_LINQ_CI;

//  PRACTICA 4 

List<Producto> productos = ProductoData.ObtenerProductos();

static void Titulo(string texto)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"-----------------------------------------------");
    Console.WriteLine($"  {texto}");
    Console.WriteLine($"------------------------------------------------");
    Console.ResetColor();
}

static void Separador() => Console.WriteLine(new string('─', 50));

static bool EsPrimo(int numero)
{
    if (numero < 2) return false;
    for (int i = 2; i <= Math.Sqrt(numero); i++)
        if (numero % i == 0) return false;
    return true;
}

// ------------------------------------------------------------------
// Ejercicio 1: Obtener todos los productos de la lista

Titulo("Ejercicio 1: Todos los productos");

var ejercicio1 = productos.ToList();

foreach (var p in ejercicio1)
{
    Console.WriteLine($"  [{p.Id:D2}] {p.Nombre,-30} ${p.Precio,8:F2}  Stock:{p.Stock}");
}


// ------------------------------------------------------------------
// Ejercicio 2: Obtener los nombres de todos los productos

Titulo("Ejercicio 2: Nombres de todos los productos");

var ejercicio2 = productos.Select(p => p.Nombre);

foreach (var nombre in ejercicio2)
{
    Console.WriteLine($"  • {nombre}");
}


// ------------------------------------------------------------------
// Ejercicio 3: Obtener los productos cuyo precio sea mayor a 500

Titulo("Ejercicio 3: Productos con precio > 500");

var ejercicio3 = productos.Where(p => p.Precio > 500);

foreach (var p in ejercicio3)
{
    Console.WriteLine($"  {p.Nombre,-30} ${p.Precio:F2}");
}

// ------------------------------------------------------------------
// Ejercicio 4: Obtener los productos con stock menor a 10

Titulo("Ejercicio 4: Productos con stock < 10");

var ejercicio4 = productos.Where(p => p.Stock < 10);

foreach (var p in ejercicio4)
{
    Console.WriteLine($"  {p.Nombre,-30} Stock: {p.Stock}");
}

// ------------------------------------------------------------------
// Ejercicio 5: Obtener los productos de la categoría "Electrónica"

Titulo("Ejercicio 5: Categoría Electrónica");

var ejercicio5 = productos.Where(p => p.Categoria == "Electrónica");

foreach (var p in ejercicio5)
{
    Console.WriteLine($"  {p.Nombre,-30} ${p.Precio:F2}");
}

// ------------------------------------------------------------------
// Ejercicio 6: Obtener los productos cuyo nombre comience con 'L'

Titulo("Ejercicio 6: Nombre comienza con 'L'");

var ejercicio6 = productos.Where(p => p.Nombre.StartsWith('L'));

foreach (var p in ejercicio6)
{
    Console.WriteLine($"  {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 7: Productos cuyo precio esté entre 100 y 500

Titulo("Ejercicio 7: Precio entre 100 y 500");

var ejercicio7 = productos.Where(p => p.Precio >= 100 && p.Precio <= 500);

foreach (var p in ejercicio7)
{
    Console.WriteLine($"  {p.Nombre,-30} ${p.Precio:F2}");
}

// ------------------------------------------------------------------
// Ejercicio 8: Productos ordenados por precio ascendente

Titulo("Ejercicio 8: Ordenados por precio ASC");

var ejercicio8 = productos.OrderBy(p => p.Precio);

foreach (var p in ejercicio8)
{
    Console.WriteLine($"  ${p.Precio,8:F2}  {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 9: Productos ordenados por precio descendente

Titulo("Ejercicio 9: Ordenados por precio DESC");

var ejercicio9 = productos.OrderByDescending(p => p.Precio);

foreach (var p in ejercicio9)
{
    Console.WriteLine($"  ${p.Precio,8:F2}  {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 10: Productos ordenados por nombre alfabéticamente

Titulo("Ejercicio 10: Ordenados por nombre A-Z");

var ejercicio10 = productos.OrderBy(p => p.Nombre);

foreach (var p in ejercicio10)
{
    Console.WriteLine($"  {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 11: Productos ordenados por stock de mayor a menor

Titulo("Ejercicio 11: Ordenados por stock DESC");

var ejercicio11 = productos.OrderByDescending(p => p.Stock);

foreach (var p in ejercicio11)
{
    Console.WriteLine($"  Stock: {p.Stock,4}  {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 12: Los primeros 5 productos más caros

Titulo("Ejercicio 12: Top 5 más caros");

var ejercicio12 = productos.OrderByDescending(p => p.Precio).Take(5);

foreach (var p in ejercicio12)
{
    Console.WriteLine($"  ${p.Precio,9:F2}  {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 13: Los 10 productos con menor stock

Titulo("Ejercicio 13: Top 10 menor stock");

var ejercicio13 = productos.OrderBy(p => p.Stock).Take(10);

foreach (var p in ejercicio13)
{
    Console.WriteLine($"  Stock: {p.Stock,4}  {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 14: Cantidad total de productos en la lista

Titulo("Ejercicio 14: Total de productos");

var ejercicio14 = productos.Count();

Console.WriteLine($"  Total de productos: {ejercicio14}");

// ------------------------------------------------------------------
// Ejercicio 15: Suma de todos los precios

Titulo("Ejercicio 15: Suma total de precios");

var ejercicio15 = productos.Sum(p => p.Precio);

Console.WriteLine($"  Suma total: ${ejercicio15:F2}");

// ------------------------------------------------------------------
// Ejercicio 16: Precio promedio de los productos

Titulo("Ejercicio 16: Precio promedio");

var ejercicio16 = productos.Average(p => p.Precio);

Console.WriteLine($"  Precio promedio: ${ejercicio16:F2}");

// ------------------------------------------------------------------
// Ejercicio 17: El producto más caro

Titulo("Ejercicio 17: Producto más caro");

var ejercicio17 = productos.MaxBy(p => p.Precio);

Console.WriteLine($"  {ejercicio17?.Nombre} → ${ejercicio17?.Precio:F2}");

// ------------------------------------------------------------------
// Ejercicio 18: El producto más barato

Titulo("Ejercicio 18: Producto más barato");

var ejercicio18 = productos.MinBy(p => p.Precio);

Console.WriteLine($"  {ejercicio18?.Nombre} → ${ejercicio18?.Precio:F2}");

// ------------------------------------------------------------------
// Ejercicio 19: ¿Hay algún producto con precio mayor a 1000?

Titulo("Ejercicio 19: ¿Algún precio > 1000?");

var ejercicio19 = productos.Any(p => p.Precio > 1000);

Console.WriteLine($"  Resultado: {ejercicio19}");

// ------------------------------------------------------------------
// Ejercicio 20: ¿Todos los productos tienen stock mayor a 5?

Titulo("Ejercicio 20: ¿Todos tienen stock > 5?");

var ejercicio20 = productos.All(p => p.Stock > 5);

Console.WriteLine($"  Resultado: {ejercicio20}");

// ------------------------------------------------------------------
// Ejercicio 21: Cuántos productos hay en la categoría "Audio"

Titulo("Ejercicio 21: Cantidad en categoría Audio");

var ejercicio21 = productos.Count(p => p.Categoria == "Audio");

Console.WriteLine($"  Productos en Audio: {ejercicio21}");

// ------------------------------------------------------------------
// Ejercicio 22: Agrupar los productos por categoría

Titulo("Ejercicio 22: Agrupados por categoría");

var ejercicio22 = productos.GroupBy(p => p.Categoria);

foreach (var grupo in ejercicio22)
{
    Console.WriteLine($"\n  [{grupo.Key}] — {grupo.Count()} productos:");

    foreach (var p in grupo)
    {
        Console.WriteLine($"      • {p.Nombre}");
    }
}

// ------------------------------------------------------------------
// Ejercicio 23: Categoría con más productos

Titulo("Ejercicio 23: Categoría con más productos");

var ejercicio23 = productos
    .GroupBy(p => p.Categoria)
    .OrderByDescending(g => g.Count())
    .First();

Console.WriteLine($"  Categoría: {ejercicio23.Key} ({ejercicio23.Count()} productos)");

// ------------------------------------------------------------------
// Ejercicio 24: Stock total de todos los productos

Titulo("Ejercicio 24: Stock total");

var ejercicio24 = productos.Sum(p => p.Stock);

Console.WriteLine($"  Stock total: {ejercicio24} unidades");

// ------------------------------------------------------------------
// Ejercicio 25: Producto con el nombre más largo

Titulo("Ejercicio 25: Nombre más largo");

var ejercicio25 = productos.OrderByDescending(p => p.Nombre.Length).First();

Console.WriteLine($"  {ejercicio25.Nombre} ({ejercicio25.Nombre.Length} caracteres)");

// ------------------------------------------------------------------
// Ejercicio 26: Producto con la descripción más corta

Titulo("Ejercicio 26: Descripción más corta");

var ejercicio26 = productos.OrderBy(p => p.Descripcion.Length).First();

Console.WriteLine($"  {ejercicio26.Nombre}: \"{ejercicio26.Descripcion}\" ({ejercicio26.Descripcion.Length} chars)");

// ------------------------------------------------------------------
// Ejercicio 27: Productos cuya descripción contenga "pantalla"

Titulo("Ejercicio 27: Descripción con 'pantalla'");

var ejercicio27 = productos.Where(p =>
    p.Descripcion.Contains("pantalla", StringComparison.OrdinalIgnoreCase));

foreach (var p in ejercicio27)
{
    Console.WriteLine($"  {p.Nombre,-30} → {p.Descripcion}");
}

// ------------------------------------------------------------------
// Ejercicio 28: Promedio de stock en categoría "Almacenamiento"

Titulo("Ejercicio 28: Promedio stock Almacenamiento");

var ejercicio28 = productos
    .Where(p => p.Categoria == "Almacenamiento")
    .Average(p => p.Stock);

Console.WriteLine($"  Promedio de stock: {ejercicio28:F2}");

// ------------------------------------------------------------------
// Ejercicio 29: Productos creados el 20/12/2022

Titulo("Ejercicio 29: Creados el 20/12/2022");

var fechaBuscada = new DateTime(2022, 12, 20);

var ejercicio29 = productos.Where(p =>
    p.FechaCreacion.Date == fechaBuscada.Date);

foreach (var p in ejercicio29)
{
    Console.WriteLine($"  {p.Nombre,-30} Creado: {p.FechaCreacion:dd/MM/yyyy}");
}

// ------------------------------------------------------------------
// Ejercicio 30: Productos cuya ID sea par

Titulo("Ejercicio 30: ID par");

var ejercicio30 = productos.Where(p => p.Id % 2 == 0);

foreach (var p in ejercicio30)
{
    Console.WriteLine($"  ID {p.Id,2}: {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 31: Productos cuya ID sea impar

Titulo("Ejercicio 31: ID impar");

var ejercicio31 = productos.Where(p => p.Id % 2 != 0);

foreach (var p in ejercicio31)
{
    Console.WriteLine($"  ID {p.Id,2}: {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 32: Productos cuyo precio tenga decimal > .50

Titulo("Ejercicio 32: Precio con decimal > .50");

var ejercicio32 = productos.Where(p => p.Precio - Math.Floor(p.Precio) > 0.50m);

foreach (var p in ejercicio32)
{
    Console.WriteLine($"  {p.Nombre,-30} ${p.Precio:F2}");
}

// ------------------------------------------------------------------
// Ejercicio 33: Productos cuyo nombre tenga más de 10 caracteres

Titulo("Ejercicio 33: Nombre con más de 10 caracteres");

var ejercicio33 = productos.Where(p => p.Nombre.Length > 10);

foreach (var p in ejercicio33)
{
    Console.WriteLine($"  ({p.Nombre.Length,2} chars) {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 34: Productos cuyo stock sea un número primo

Titulo("Ejercicio 34: Stock es número primo");

var ejercicio34 = productos.Where(p => EsPrimo(p.Stock));

foreach (var p in ejercicio34)
{
    Console.WriteLine($"  {p.Nombre,-30} Stock: {p.Stock}");
}

// ------------------------------------------------------------------
// Ejercicio 35: Productos cuyo nombre contenga "Pro"

Titulo("Ejercicio 35: Nombre contiene 'Pro'");

var ejercicio35 = productos.Where(p =>
    p.Nombre.Contains("Pro", StringComparison.OrdinalIgnoreCase));

foreach (var p in ejercicio35)
{
    Console.WriteLine($"  {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 36: Productos cuyo stock sea múltiplo de 5

Titulo("Ejercicio 36: Stock múltiplo de 5");

var ejercicio36 = productos.Where(p => p.Stock % 5 == 0);

foreach (var p in ejercicio36)
{
    Console.WriteLine($"  {p.Nombre,-30} Stock: {p.Stock}");
}

// ------------------------------------------------------------------
// Ejercicio 37: Productos con descripción de más de 20 caracteres

Titulo("Ejercicio 37: Descripción con más de 20 caracteres");

var ejercicio37 = productos.Where(p => p.Descripcion.Length > 20);

foreach (var p in ejercicio37)
{
    Console.WriteLine($"  ({p.Descripcion.Length} chars) {p.Nombre}: {p.Descripcion}");
}

// ------------------------------------------------------------------
// Ejercicio 38: Productos cuyo precio sea número redondo (sin decimales)

Titulo("Ejercicio 38: Precio sin decimales");

var ejercicio38 = productos.Where(p => p.Precio % 1 == 0);

foreach (var p in ejercicio38)
{
    Console.WriteLine($"  {p.Nombre,-30} ${p.Precio:F2}");
}

// ------------------------------------------------------------------
// Ejercicio 39: Productos con exactamente dos palabras en el nombre

Titulo("Ejercicio 39: Nombre con exactamente 2 palabras");

var ejercicio39 = productos.Where(p =>
    p.Nombre.Trim().Split(' ').Length == 2);

foreach (var p in ejercicio39)
{
    Console.WriteLine($"  {p.Nombre}");
}

// ------------------------------------------------------------------
// Ejercicio 40: Cantidad de productos que NO pertenecen a "General"

Titulo("Ejercicio 40: Productos que NO son categoría General");

var ejercicio40 = productos.Count(p => p.Categoria != "General");

Console.WriteLine($"  Cantidad: {ejercicio40} productos");

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine(" Todos los ejercicios completados :)");
Console.ResetColor();
Console.WriteLine();
