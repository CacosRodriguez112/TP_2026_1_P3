//Programa principal

// Crear intancia del gestor de productos

GestorProductos gestor = new GestorProductos();

// Actividad 1: Implementar las estructuras de datos
Console.WriteLine("=== Actividad 1: Estructura de datos ===");

//Agregar productos
gestor.AgregarProducto(new Producto
{
    Id = 3,
    Nombre = "Laptop",
    CodigoBarra = "123456",
    Categoria = "Electronica",
    Precio = 300,
    Stock = 10
});

gestor.AgregarProducto(new Producto
{
    Id = 16,
    Nombre = "Mouse",
    CodigoBarra = "7890123",
    Categoria = "Electronica",
    Precio = 100,
    Stock = 8
});

gestor.AgregarProducto(new Producto
{
    Id = 1,
    Nombre = "Chicles",
    CodigoBarra = "159263",
    Categoria = "Dulces",
    Precio = 2,
    Stock = 50
});

gestor.AgregarProducto(new Producto
{
    Id = 6,
    Nombre = "Manzanas",
    CodigoBarra = "7845963",
    Categoria = "Frutas",
    Precio = 10,
    Stock = 20
});

//Mostrar inventario
gestor.MostrarInventario();

//Mostrar productos por categoria
gestor.MostrarProductosPorCategoria("Electronica");

//Obtener lista de productos}
//List<Producto> nuevaLista = gestor.ObtenerListaProductos();

//Buscar producto por codigo de barras  //DICCIONARIO
Console.WriteLine("Buscando producto con codigo de barras '7845963':");
Producto productoEncontrado = gestor.BuscarPorCodigo("7845963");
Console.WriteLine(productoEncontrado != null ? productoEncontrado.ToString() : "Producto no encontrado.");

//Existe producto
Console.WriteLine("Verificando existencia del producto con codigo de barras '159263':");
Console.WriteLine($"El producto con codigo 159263: {gestor.ExixteProducto("159263")}");
Console.WriteLine($"El producto con codigo 265892: {gestor.ExixteProducto("265892")}");

//Eliminar producto
Console.WriteLine("Eliminando producto con codigo de barras '159263':");
Console.WriteLine($"El producto con codigo 159263 fue eliminado: {gestor.EliminarProducto("159263")}");


//Mostrar inventario actualizado
gestor.MostrarInventario();

Console.WriteLine();
// Actividad 2: Implementar algoritmos de ordenamiento
Console.WriteLine("\n=== Actividad 2: Algoritmos de ordenamiento ===");

//Crear copia de la lista para ordenamiento
//Obtener lista de productos}
List<Producto> nuevaLista = gestor.ObtenerListaProductos();

//Ordenamiento por QuickSort 
Console.WriteLine("Ordenamiento por precio (QuickSort):");
OrdenadorSimplificado.QuickSortporPrecio(nuevaLista);
ImprimirListaProductos(nuevaLista);

//Ordenamiento por Nombre (MergeSort)
Console.WriteLine("Ordenamiento por Nombre (MergeSort):");
List<Producto> productosOrdenadosporNombre = OrdenadorSimplificado.MergeSortPorNombre(new List<Producto>(gestor.ObtenerListaProductos()));
ImprimirListaProductos(nuevaLista);

Console.WriteLine();
// Actividad 3: Implementar algoritmos de busqueda
Console.WriteLine("\n=== Actividad 3: Algoritmos de busqueda ===");

//Ordenar por Id para busqueda binaria
List<Producto> productosparaBusqueda = new List<Producto>(gestor.ObtenerListaProductos());
OrdenadorSimplificado.QuickSortporId(productosparaBusqueda);

//Busqueda binaria por Id
Console.WriteLine("Busqueda binaria por Id (ID = 16):");
var (productoBIN, iteracionesBinaria) = BuscadorSimplificado.BusquedaBinaria(productosparaBusqueda, 16);
Console.WriteLine($"Resultado: {(productoBIN != null ? productoBIN.ToString() : "Producto no encontrado.")}, Iteraciones: {iteracionesBinaria}");

//Busqueda secuencial por Nombre
Console.WriteLine("Busqueda secuencial por Nombre (Nombre = 'Manzanas'):");
var (productoSEQ, iteracionesSecuencial) = BuscadorSimplificado.BusquedaSecuencialNombre(gestor.ObtenerListaProductos(), "Manzanas");
Console.WriteLine($"Resultado: {(productoSEQ != null ? productoSEQ.ToString() : "Producto no encontrado.")}, Iteraciones: {iteracionesSecuencial}");

//Comparacion de eficiencia
Console.WriteLine("\nComparacion de eficiencia:");
Console.WriteLine($"Busqueda Binaria Iteraciones: {iteracionesBinaria}");
Console.WriteLine($"Busqueda Secuencial Iteraciones: {iteracionesSecuencial}");
//Metodo auxiliar para imprimir lista
static void ImprimirListaProductos(List<Producto> productos)
{
    foreach (Producto p in productos)
    {
        Console.WriteLine(p.ToString());
    }
}