using StoreApp.Domain.Customers.Entities;
using StoreApp.Domain.Categories.Entities;
using StoreApp.Domain.Products.Entities;
using StoreApp.Domain.Orders.Entities;

using Microsoft.EntityFrameworkCore;

namespace StoreApp.Infrastructure.Persistence;

public class StoreAppDbContext : DbContext
{
    public StoreAppDbContext(DbContextOptions<StoreAppDbContext> options)
    : base(options){}

    public DbSet<Customer> Customers {get; set;}
    public DbSet<Product> Products {get; set;}
    public DbSet<Category> Categories {get; set;}
    public DbSet<Order> Orders {get; set;}
    public DbSet<OrderItem> OrderItems { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreAppDbContext).Assembly);
    }
}
