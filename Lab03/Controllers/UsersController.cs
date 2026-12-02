using Microsoft.AspNetCore.Mvc;

namespace Lab03.Controllers;

public sealed class UsersController : Controller
{
    [HttpGet("/users/index")]
    public IActionResult Index() => Unauthorized();

    [HttpPost("/users/index")]
    public IActionResult AuthorizeList([FromForm] string? key) =>
        key == "df2323eoT" ? View("Index", new[] { "Alex", "Maria" }) : Unauthorized();
}
