using CircuitoMX.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CircuitoMX.Api.Data;

public class CircuitoMXDbContext(DbContextOptions<CircuitoMXDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Category>().HasData(CircuitoMXSeedData.Categories);
        modelBuilder.Entity<Product>().HasData(CircuitoMXSeedData.Products);
    }
}
