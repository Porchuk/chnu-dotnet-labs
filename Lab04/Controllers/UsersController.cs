using Lab04.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab04.Controllers;

public sealed class UsersController(UserStore store) : Controller
{
    public IActionResult Index() => View(store.Users.Values.OrderBy(user => user.Id).ToArray());

    [HttpGet]
    public IActionResult Create([FromQuery] UserInput input) => View(input);

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create([FromQuery] UserInput input, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!ModelState.IsValid)
            return View(input);

        var id = store.Add(input);
        return RedirectToAction(nameof(Details), new { id });
    }

    public IActionResult Details(int id) =>
        store.Users.TryGetValue(id, out var user) ? View(user) : NotFound();
}
