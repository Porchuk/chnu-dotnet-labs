using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using ShoppingSystemWeb.Controllers;
using ShoppingSystemWeb.Data;
using ShoppingSystemWeb.Models;

namespace ShoppingSystemWeb.Tests;

public sealed class ProductCrudTests
{
    [Test]
    public async Task ProductCanBeCreatedReadUpdatedAndDeleted()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ShoppingSystemWebContext>().UseSqlite(connection).Options;
        await using var database = new ShoppingSystemWebContext(options);
        await database.Database.EnsureCreatedAsync();
        var controller = new ProductsController(database);

        var product = new Product
        {
            Title = "Fresh apples", Category = "Fruit", Price = 45.25m,
            ExpiredDate = new DateTime(2026, 12, 20)
        };
        Assert.That(await controller.Create(product), Is.TypeOf<RedirectToActionResult>());

        var view = (ViewResult)await controller.Details(product.Id);
        Assert.That(((Product)view.Model!).Title, Is.EqualTo("Fresh apples"));

        product.Price = 42.50m;
        Assert.That(await controller.Edit(product.Id, product), Is.TypeOf<RedirectToActionResult>());
        database.ChangeTracker.Clear();
        Assert.That((await database.Product.SingleAsync()).Price, Is.EqualTo(42.50m));

        Assert.That(await controller.DeleteConfirmed(product.Id), Is.TypeOf<RedirectToActionResult>());
        Assert.That(await database.Product.AnyAsync(), Is.False);
        Assert.That(await controller.Details(product.Id), Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public async Task CreateWithValidationErrorsDoesNotWriteToDatabase()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ShoppingSystemWebContext>().UseSqlite(connection).Options;
        await using var database = new ShoppingSystemWebContext(options);
        await database.Database.EnsureCreatedAsync();
        var controller = new ProductsController(database);
        controller.ModelState.AddModelError(nameof(Product.Title), "Required");

        Assert.That(await controller.Create(new Product()), Is.TypeOf<ViewResult>());
        Assert.That(await database.Product.AnyAsync(), Is.False);
    }
}
