using BSUIR_Tsepkov.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BSUIR_Tsepkov.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasIndex(c => c.NormalizedName).IsUnique();
            // SQLite не поддерживает decimal в сортировке/агрегатах, храним как double
            modelBuilder.Entity<Product>().Property(p => p.Price).HasConversion<double>();
        }
    }
}
