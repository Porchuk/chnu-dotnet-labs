using System.ComponentModel.DataAnnotations;

namespace Lab04.Models;

public sealed record Category(int Id, [property: Required] string Name);
