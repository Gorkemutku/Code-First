using WEB_ODEV;

Console.WriteLine("Veri tabanına bağlanılıyor...");

using (var context = new AppDbContext())
{
    // 1. Yeni bir ürün nesnesi oluşturuyoruz
    var yeniUrun = new Product 
    { 
        Name = "MacBook Pro M3", 
        Price = 85000, 
        Stock = 5 
    };

    // 2. Bu ürünü context'e (takibe) ekliyoruz
    context.Products.Add(yeniUrun);

    // 3. Değişiklikleri SQL Server'a gönderiyoruz (Asıl işlem burada!)
    context.SaveChanges();

    Console.WriteLine("Ürün başarıyla eklendi!");

    // 4. Verileri kontrol etmek için tekrar çekelim
    var urunler = context.Products.ToList();
    Console.WriteLine("\n--- Mevcut Ürünler ---");
    foreach (var p in urunler)
    {
        Console.WriteLine($"ID: {p.Id} | İsim: {p.Name} | Fiyat: {p.Price} TL");
    }
}