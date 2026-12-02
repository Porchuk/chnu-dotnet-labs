using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Lab03.Models;
using Lab03.Services;

namespace Lab03.Controllers;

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
    public async Task<IActionResult> Create([Bind("Name,Price,Description,CategoryId")] Product product)
    {
        await LoadCategories(product, validate: true);
        if (!ModelState.IsValid)
            return View(product);
        return RedirectToAction(nameof(Index), new { id = await products.AddAsync(product) });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        await LoadCategories();
        return await Show(id, nameof(Edit));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Price,Description,CategoryId")] Product product)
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

    private async Task LoadCategories(Product? product = null, bool validate = false)
    {
        var categories = await products.GetCategoriesAsync();
        ViewBag.Categories = new SelectList(categories, nameof(Category.Id), nameof(Category.Name), product?.CategoryId);
        if (validate && product?.CategoryId is int id && !categories.Any(c => c.Id == id))
            ModelState.AddModelError(nameof(Product.CategoryId), "Choose an existing category.");
    }
}
