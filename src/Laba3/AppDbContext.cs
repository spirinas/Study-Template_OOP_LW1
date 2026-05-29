using Microsoft.EntityFrameworkCore;

namespace ShopApi;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Электроника" },
            new Category { Id = 2, Name = "Одежда" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Телефон", Price = 30000, Stock = 10, CategoryId = 1 },
            new Product { Id = 2, Name = "Ноутбук", Price = 75000, Stock = 5, CategoryId = 1 },
            new Product { Id = 3, Name = "Куртка", Price = 5000, Stock = 20, CategoryId = 2 }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Иван Иванов", Email = "ivan@mail.ru" },
            new Customer { Id = 2, Name = "Мария Петрова", Email = "maria@mail.ru" }
        );
    }
}
