using Microsoft.EntityFrameworkCore;
using SupermarketSystemV1.Models;

namespace SupermarketSystemV1.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        public DbSet<Sale> Sales { get; set; }

        public DbSet<SaleItem> SaleItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=SupermarketDB;Trusted_Connection=True;"
            );
        }
    }
}