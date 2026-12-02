using Lab05.Data;
using Lab05.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab05.Controllers;

public sealed class SupermarketsController(ShoppingContext db) : Controller
{
    public async Task<IActionResult> Index(int page = 1)
    {
        const int pageSize = 3;
        var count = await db.Supermarkets.CountAsync();
        var pages = Math.Max(1, (count + pageSize - 1) / pageSize);
        page = Math.Clamp(page, 1, pages);
        ViewBag.Page = page;
        ViewBag.Pages = pages;
        return View(await db.Supermarkets.AsNoTracking().OrderBy(s => s.Name).ThenBy(s => s.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync());
    }

    public async Task<IActionResult> Details(int id) =>
        await db.Supermarkets.FindAsync(id) is { } item ? View(item) : NotFound();

    [HttpGet]
    public async Task<IActionResult> Form(int? id)
    {
        ViewBag.Edit = id.HasValue;
        var item = id.HasValue ? await db.Supermarkets.FindAsync(id.Value) : new Supermarket();
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(int? id, [Bind("Name,Address")] Supermarket input)
    {
        ViewBag.Edit = id.HasValue;
        input.Id = id ?? 0;
        if (!ModelState.IsValid)
            return View(input);

        var current = id.HasValue ? await db.Supermarkets.FindAsync(id.Value) : new Supermarket();
        if (current is null)
            return NotFound();
        current.Name = input.Name;
        current.Address = input.Address;
        if (!id.HasValue)
            db.Supermarkets.Add(current);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { current.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Supermarkets.FindAsync(id);
        if (item is null)
            return NotFound();
        db.Supermarkets.Remove(item);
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
