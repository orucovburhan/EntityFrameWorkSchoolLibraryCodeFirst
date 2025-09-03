using EntityFrameworkHw4.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkHw4.Context;

public class AppDbContext: DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=ShopAppDb;User Id=sa;Password=MyS3cure_P@ssw0rd123;TrustServerCertificate=True;");
        base.OnConfiguring(optionsBuilder);
    }
    public DbSet<Authors> Authors { get; set; }
    public DbSet<Books> Books { get; set; }
    public DbSet<BookTypes> BookTypes { get; set; }
    public DbSet<Operations> Operations { get; set; }
    public DbSet<Students> Students { get; set; }
}