using Lab05.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab05.Data;

public sealed class ShoppingContext(DbContextOptions<ShoppingContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supermarket> Supermarkets => Set<Supermarket>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetails> OrderDetails => Set<OrderDetails>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<OrderDetails>().HasKey(d => new { d.OrderId, d.ProductId });
        model.Entity<OrderDetails>().HasOne(d => d.Product).WithMany().OnDelete(DeleteBehavior.Restrict);
        model.Entity<Order>().HasOne(o => o.Customer).WithMany().OnDelete(DeleteBehavior.Restrict);
        model.Entity<Order>().HasOne(o => o.Supermarket).WithMany().OnDelete(DeleteBehavior.Restrict);
    }
}
