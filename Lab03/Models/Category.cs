using System.ComponentModel.DataAnnotations;

namespace Lab03.Models;

public sealed record Category(int Id, [property: Required] string Name);
