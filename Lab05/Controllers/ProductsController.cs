using Lab05.Data;
using Lab05.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab05.Controllers;

public sealed class ProductsController(ShoppingContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync());

    public async Task<IActionResult> Details(int id) =>
        await db.Products.FindAsync(id) is { } item ? View(item) : NotFound();

    [HttpGet]
    public async Task<IActionResult> Form(int? id)
    {
        ViewBag.Edit = id.HasValue;
        var item = id.HasValue ? await db.Products.FindAsync(id.Value) : new Product();
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(int? id, [Bind("Name,Price")] Product input)
    {
        ViewBag.Edit = id.HasValue;
        input.Id = id ?? 0;
        if (!ModelState.IsValid)
            return View(input);

        var current = id.HasValue ? await db.Products.FindAsync(id.Value) : new Product();
        if (current is null)
            return NotFound();
        current.Name = input.Name;
        current.Price = input.Price;
        if (!id.HasValue)
            db.Products.Add(current);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { current.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Products.FindAsync(id);
        if (item is null)
            return NotFound();
        db.Products.Remove(item);
        try
        {
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "This record could not be deleted. Check whether an order uses it.");
            return View("Details", item);
        }
    }
}
