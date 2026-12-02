using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Lab04.Models;
using Lab04.Services;

namespace Lab04.Controllers;

public sealed class ProductsController(IProductService products) : Controller
{
    [HttpGet("/products"), HttpGet("/products/index"), HttpGet("/items"), HttpGet("/items/index"), HttpGet("/")]
    public async Task<IActionResult> Index(string? search, decimal? maxPrice)
    {
        var list = await products.GetAllAsync();
        return View(list.Where(p => (string.IsNullOrWhiteSpace(search) ||
            p.Name.Contains(search, StringComparison.OrdinalIgnoreCase)) &&
            (!maxPrice.HasValue || p.Price <= maxPrice.Value)).ToArray());
    }

    [HttpGet("/products/{id:int}", Name = "product-details")]
    public Task<IActionResult> Details(int id) => Show(id, nameof(Details));
    [HttpGet]
    public Task<IActionResult> Delete(int id) => Show(id, nameof(Delete));

    [HttpGet("/products/{id:int}/info")]
    public async Task<IActionResult> Info(int id) =>
        await products.GetByIdAsync(id) is { } product ? Json(product) : NotFound();

    [HttpGet("/products/create"), HttpGet("/products/new")]
    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        return View(new Product());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Price,Description,CategoryId,Type")] Product product)
    {
        await LoadCategories(product, validate: true);
        if (!ModelState.IsValid)
            return View(product);
        return RedirectToAction(nameof(Details), new { id = await products.AddAsync(product) });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        await LoadCategories();
        return await Show(id, nameof(Edit));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Price,Description,CategoryId,Type")] Product product)
    {
        product.Id = id;
        if (await products.GetByIdAsync(id) is null)
            return NotFound();
        await LoadCategories(product, validate: true);
        if (!ModelState.IsValid)
            return View(product);
        return await products.UpdateAsync(product) ? RedirectToAction(nameof(Details), new { id }) : NotFound();
    }

    [HttpPost, ActionName(nameof(Delete)), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) =>
        await products.DeleteAsync(id) ? RedirectToAction(nameof(Index)) : NotFound();

    private async Task<IActionResult> Show(int id, string view) =>
        await products.GetByIdAsync(id) is { } product ? View(view, product) : MissingProduct();

    [HttpGet("/products/missing")]
    public IActionResult MissingProduct()
    {
        Response.StatusCode = 404;
        return View("MissingProduct");
    }

    [HttpGet]
    public async Task<IActionResult> Prices(ProductType type) => View(await PriceRows(type));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Prices(ProductType type, PriceRow[] rows)
    {
        var current = await PriceRows(type);
        if (rows.Select(r => r.Id).Distinct().Count() != rows.Length ||
            !current.Select(r => r.Id).SequenceEqual(rows.Select(r => r.Id)))
            ModelState.AddModelError("", "The category has changed. Reload the page and try again.");
        if (ModelState.IsValid && await products.UpdatePricesAsync(type, rows.ToDictionary(r => r.Id, r => r.Price)))
            return RedirectToAction(nameof(Index));

        if (ModelState.IsValid)
            ModelState.AddModelError("", "Prices could not be saved. Reload the page and try again.");
        return View(current);
    }

    private async Task<PriceRow[]> PriceRows(ProductType type)
    {
        ViewBag.Type = type;
        return (await products.GetAllAsync()).Where(p => p.Type == type)
            .Select(p => new PriceRow { Id = p.Id, Name = p.Name, Price = p.Price }).ToArray();
    }

    private async Task LoadCategories(Product? product = null, bool validate = false)
    {
        var categories = await products.GetCategoriesAsync();
        ViewBag.Categories = new SelectList(categories, nameof(Category.Id), nameof(Category.Name), product?.CategoryId);
        if (validate && product?.CategoryId is int id && !categories.Any(c => c.Id == id))
            ModelState.AddModelError(nameof(Product.CategoryId), "Choose an existing category.");
    }
}
