public class GestorProductos
{
    //LISTA: para mantener orden de inserción
    private List<Producto> listaProductos = new List<Producto>();

    //DICCIONARIO: busquedas
    private Dictionary<string, Producto> diccionarioporCodigo = new Dictionary<string, Producto>();

    public List<Producto> ObtenerListaProductos()
    {
        return new List<Producto>(listaProductos);
    }

    //Operaciones LISTA
    public void AgregarProducto(Producto p)
    {
        //Validar codigo de barras unico
        if (diccionarioporCodigo.ContainsKey(p.CodigoBarra))
        {
            throw new Exception("El codigo de barra ya existe.");
        }
        listaProductos.Add(p);
        diccionarioporCodigo[p.CodigoBarra] = p;
    }



    public void MostrarInventario()
    {
        Console.WriteLine("Inventario en orden de ingreso:");
        foreach (var item in listaProductos)
        {
            Console.WriteLine(item.ToString());
        }
    }

    public void MostrarProductosPorCategoria(string categoria)
    {
        //Usamos lista recorridos secuenciales
        Console.WriteLine($"Productos en la categoria: {categoria}");
        foreach (var item in listaProductos)
        {
            if (item.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(item.ToString());
            }
        }
    }

    //Operaciones DICCIONARIO (Busquedas)
    public Producto BuscarPorCodigo(string codigoBarras)
    {
        return diccionarioporCodigo.TryGetValue(codigoBarras, out var producto) ? producto : null;
    }

    public bool ExixteProducto(string codigoBarras)
    {
        return diccionarioporCodigo.ContainsKey(codigoBarras);
    }

    public bool EliminarProducto(string codigoBarras)
    {
        if (diccionarioporCodigo.TryGetValue(codigoBarras, out var producto))
        {
            listaProductos.Remove(producto);
            diccionarioporCodigo.Remove(codigoBarras);
            return true;
        }
        return false;
    }
}
