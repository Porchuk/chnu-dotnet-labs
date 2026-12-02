using System.ComponentModel.DataAnnotations;

namespace Lab04.Models;

public sealed class PriceRow
{
    public int Id { get; set; }
    public string? Name { get; set; }
    [Range(typeof(decimal), "0", "100000")]
    public decimal Price { get; set; }
}
