using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ProductsCrud.Models;

public sealed record Product
{
    public int Id { get; set; }
    [Required, StringLength(120)]
    public string Name { get; set; } = "";
    [Range(typeof(decimal), "0", "100000")]
    public decimal Price { get; set; }
    [StringLength(1000)]
    public string? Description { get; set; }
    [Required]
    public int? CategoryId { get; set; }
    [ValidateNever]
    public Category? Category { get; init; }
}
