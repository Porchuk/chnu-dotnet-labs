using Lab05.Data;
using Lab05.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Lab05.Controllers;

public sealed class ShoppingController(ShoppingContext db) : Controller
{
    public IActionResult Index() => View();

    public async Task<IActionResult> Orders() => View(await db.Orders
        .Include(o => o.Customer).Include(o => o.Supermarket)
        .OrderByDescending(o => o.Date).ThenByDescending(o => o.Id).ToListAsync());

    public async Task<IActionResult> OrderDetails(int id)
    {
        var order = await FindOrder(id);
        return order == null ? NotFound() : View(order);
    }

    [HttpGet]
    public async Task<IActionResult> OrderForm(int? id)
    {
        var input = new OrderInput();
        if (id.HasValue)
        {
            var order = await FindOrder(id.Value);
            if (order is null)
                return NotFound();
            input = new OrderInput { CustomerId = order.CustomerId, SupermarketId = order.SupermarketId,
                Date = order.Date, Lines = order.Details.Select(d => new LineInput
                    { ProductId = d.ProductId, Quantity = d.Quantity }).ToList() };
        }
        return await DisplayForm(input, id);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> OrderForm(int? id, OrderInput input)
    {
        var order = id.HasValue ? await FindOrder(id.Value) : new Order();
        if (order is null)
            return NotFound();
        var products = await db.Products.ToDictionaryAsync(p => p.Id);
        var selected = input.Lines.Where(l => l.Quantity > 0).ToArray();
        if (selected.Length == 0 || selected.Select(l => l.ProductId).Distinct().Count() != selected.Length ||
            selected.Any(l => !products.ContainsKey(l.ProductId)))
            ModelState.AddModelError("", "Select at least one available product and enter its quantity.");
        if (!await db.Customers.AnyAsync(c => c.Id == input.CustomerId))
            ModelState.AddModelError(nameof(input.CustomerId), "Choose an existing customer.");
        if (!await db.Supermarkets.AnyAsync(s => s.Id == input.SupermarketId))
            ModelState.AddModelError(nameof(input.SupermarketId), "Choose an existing supermarket.");
        if (!ModelState.IsValid)
            return await DisplayForm(input, id);

        order.Date = input.Date!.Value;
        order.CustomerId = input.CustomerId!.Value;
        order.SupermarketId = input.SupermarketId!.Value;
        foreach (var obsolete in order.Details.Where(d => !selected.Any(l => l.ProductId == d.ProductId)).ToArray())
            db.OrderDetails.Remove(obsolete);
        foreach (var item in selected)
        {
            var line = order.Details.SingleOrDefault(d => d.ProductId == item.ProductId);
            if (line is null)
                order.Details.Add(new OrderDetails { ProductId = item.ProductId, Quantity = item.Quantity,
                    UnitPrice = products[item.ProductId].Price });
            else
                line.Quantity = item.Quantity;
        }
        if (!id.HasValue)
            db.Orders.Add(order);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(OrderDetails), new { order.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null)
            return NotFound();
        db.Orders.Remove(order);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Orders));
    }

    private Task<Order?> FindOrder(int id) => db.Orders.Include(o => o.Customer)
        .Include(o => o.Supermarket).Include(o => o.Details).ThenInclude(d => d.Product)
        .SingleOrDefaultAsync(o => o.Id == id);

    private async Task<IActionResult> DisplayForm(OrderInput input, int? id)
    {
        var products = await db.Products.OrderBy(p => p.Id).ToListAsync();
        ViewBag.Products = products;
        ViewBag.Customers = new SelectList(await db.Customers.OrderBy(c => c.LastName).ToListAsync(), "Id", "FullName");
        ViewBag.Supermarkets = new SelectList(await db.Supermarkets.OrderBy(s => s.Name).ToListAsync(), "Id", "Name");
        ViewBag.OrderId = id;
        input.Lines = products.Select(p => input.Lines.FirstOrDefault(l => l.ProductId == p.Id) ??
            new LineInput { ProductId = p.Id }).ToList();
        return View("OrderForm", input);
    }
}
