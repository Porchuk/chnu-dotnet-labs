using Lab05.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab05.Data;

public static class SampleData
{
    public static async Task SeedAsync(ShoppingContext db)
    {
        if (!await db.Database.EnsureCreatedAsync())
            return;

        db.Products.AddRange(new Product { Name = "Bread", Price = 35 },
            new Product { Name = "Milk", Price = 52.5m }, new Product { Name = "Apples", Price = 48 });
        db.Customers.AddRange(
            new Customer { FirstName = "Olena", LastName = "Koval", Address = "10 Main St." },
            new Customer { FirstName = "Danylo", LastName = "Melnyk", Address = "12 Park St." });
        db.Supermarkets.AddRange(Enumerable.Range(1, 8)
            .Select(i => new Supermarket { Name = $"Market {i}", Address = $"{i} Central Ave." }));
        await db.SaveChangesAsync();
    }
}
