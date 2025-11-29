using InterAdria.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace InterAdria.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Laptop Pro 15",
                Category = "Electronics",
                Price = 1299.99m,
                StockQuantity = 25,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = 2,
                Name = "Wireless Mouse",
                Category = "Electronics",
                Price = 29.99m,
                StockQuantity = 150,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = 3,
                Name = "Office Chair",
                Category = "Furniture",
                Price = 249.99m,
                StockQuantity = 0,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = 4,
                Name = "Standing Desk",
                Category = "Furniture",
                Price = 599.99m,
                StockQuantity = 10,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = 5,
                Name = "USB-C Cable",
                Category = "Accessories",
                Price = 15.99m,
                StockQuantity = 200,
                CreatedAt = DateTime.UtcNow
            }
        );
    }
}
