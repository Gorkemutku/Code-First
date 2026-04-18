namespace WEB_ODEV;

public class Product
{
    public int Id { get; set; } // Otomatik Primary Key olur
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}