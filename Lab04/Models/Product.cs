using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Lab04.Models;

public enum ProductType { Toy, Technique, Clothes, Transport }

public sealed record Product : IValidatableObject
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
    [EnumDataType(typeof(ProductType))]
    public ProductType Type { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrEmpty(Description) &&
            (Description.Length <= 2 || Description == Name || !Description.StartsWith(Name, StringComparison.Ordinal)))
            yield return new ValidationResult("The description must be longer than two characters, start with the name, and differ from it.", [nameof(Description)]);
    }

    [ValidateNever]
    public Category? Category { get; init; }
}
