using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab02.Controllers;

public sealed class HomeController : Controller
{
    private static readonly string[] Markets = ["Silpo", "ATB", "Metro"];
    private static readonly Dictionary<string, int> Items = new()
    {
        ["Apples"] = 3,
        ["Milk"] = 2,
        ["Bread"] = 1
    };

    public IActionResult Index() => View();
    public IActionResult SprintTasks() => View();
    public IActionResult Greetings() => View();
    public IActionResult ProductInfo() => View();
    public IActionResult SuperMarkets()
    {
        ViewBag.Markets = Markets;
        return View();
    }
    public IActionResult ShoppingList() => View(Items);

    [HttpGet]
    public IActionResult ShoppingCart() => Cart();

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ShoppingCart(string customer, string address, string market, string delivery, string[] products)
    {
        if (string.IsNullOrWhiteSpace(customer) || string.IsNullOrWhiteSpace(address) ||
            !Markets.Contains(market) || !DeliveryDates().Contains(delivery) ||
            products.Length == 0 || products.Any(product => !Items.ContainsKey(product)))
        {
            ModelState.AddModelError("", "Complete all fields and select valid products and delivery options.");
            return Cart();
        }

        ViewBag.Confirmation = $"Order for {customer} from {market} will be delivered to {address} on {delivery}. Products: {string.Join(", ", products)}.";
        return Cart();
    }

    private static string[] DeliveryDates() => Enumerable.Range(1, 3)
        .Select(day => DateTime.Today.AddDays(day).ToString("yyyy-MM-dd")).ToArray();

    private IActionResult Cart()
    {
        ViewBag.Markets = new SelectList(Markets);
        ViewBag.Products = new MultiSelectList(Items.Keys);
        return View("ShoppingCart", DeliveryDates());
    }
}
