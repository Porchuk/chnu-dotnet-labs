using Lab05.Data;
using Lab05.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab05.Controllers;

public sealed class CustomersController(ShoppingContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, string? sort)
    {
        var query = db.Customers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.FirstName.Contains(search) || c.LastName.Contains(search));
        var sorted = sort switch
        {
            "last-desc" => query.OrderByDescending(c => c.LastName),
            "address" => query.OrderBy(c => c.Address),
            "address-desc" => query.OrderByDescending(c => c.Address),
            _ => query.OrderBy(c => c.LastName)
        };
        ViewBag.Search = search;
        return View(await sorted.ThenBy(c => c.Id).ToListAsync());
    }

    public async Task<IActionResult> Details(int id) =>
        await db.Customers.FindAsync(id) is { } item ? View(item) : NotFound();

    [HttpGet]
    public async Task<IActionResult> Form(int? id)
    {
        ViewBag.Edit = id.HasValue;
        var item = id.HasValue ? await db.Customers.FindAsync(id.Value) : new Customer();
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(int? id, [Bind("FirstName,LastName,Address")] Customer input)
    {
        ViewBag.Edit = id.HasValue;
        input.Id = id ?? 0;
        if (!ModelState.IsValid)
            return View(input);

        var current = id.HasValue ? await db.Customers.FindAsync(id.Value) : new Customer();
        if (current is null)
            return NotFound();
        current.FirstName = input.FirstName;
        current.LastName = input.LastName;
        current.Address = input.Address;
        if (!id.HasValue)
            db.Customers.Add(current);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { current.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Customers.FindAsync(id);
        if (item is null)
            return NotFound();
        db.Customers.Remove(item);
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
