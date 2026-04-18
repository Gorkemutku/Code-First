using Microsoft.EntityFrameworkCore;

namespace WEB_ODEV;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    // Trusted_Connection=True kısmını tamamen kaldırıyoruz.
    // Docker'da verdiğin şifreyi Password kısmına yaz.
    optionsBuilder.UseSqlServer("Server=localhost,1433;Database=WEB_ODEV_DB;User Id=sa;Password=Sifre123!;TrustServerCertificate=True;");
}
}