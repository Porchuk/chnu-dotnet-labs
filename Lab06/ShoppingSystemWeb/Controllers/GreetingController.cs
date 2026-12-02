using Microsoft.AspNetCore.Mvc;
using ShoppingSystemWeb.Services;

namespace ShoppingSystemWeb.Controllers;

public sealed class GreetingController(IGreetingService greetings) : Controller
{
    public IActionResult Index(string? name)
    {
        var visitor = string.IsNullOrWhiteSpace(name) ? "guest" : name.Trim();
        return View(model: greetings.Greet(visitor));
    }
}
