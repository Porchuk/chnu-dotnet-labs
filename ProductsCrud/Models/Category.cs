using System.ComponentModel.DataAnnotations;

namespace ProductsCrud.Models;

public sealed record Category(int Id, [property: Required] string Name);
