public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string CodigoBarra { get; set; } // Campo unico
    public string Categoria { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }

    public override string ToString()
    {
        return $"[{Id}] {CodigoBarra} - {Nombre} | ${Precio} Stock: {Stock} | ({Categoria}):";
    }

}