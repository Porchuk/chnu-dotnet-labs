using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;

namespace Lab04.Models;

public sealed class UserInput
{
    [Required]
    public string FirstName { get; set; } = "";
    [Required]
    public string LastName { get; set; } = "";
    [Required, EmailAddress]
    public string Email { get; set; } = "";
}

public sealed record User(int Id, string FirstName, string LastName, string Email);

public sealed class UserStore
{
    private int lastId;
    public ConcurrentDictionary<int, User> Users { get; } = new();

    public int Add(UserInput input)
    {
        var id = Interlocked.Increment(ref lastId);
        Users[id] = new User(id, input.FirstName, input.LastName, input.Email);
        return id;
    }
}
