using System.ComponentModel.DataAnnotations;

namespace Lab05.Models;

public abstract class Entity
{
    public int Id { get; set; }
}

public sealed class Product : Entity
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [Range(typeof(decimal), "0.01", "100000")]
    public decimal Price { get; set; }
}

public sealed class Customer : Entity
{
    [Required, StringLength(100)]
    public string FirstName { get; set; } = "";
    [Required, StringLength(100)]
    public string LastName { get; set; } = "";
    [Required, StringLength(200)]
    public string Address { get; set; } = "";
    public string FullName => $"{FirstName} {LastName}";
}

public sealed class Supermarket : Entity
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [Required, StringLength(200)]
    public string Address { get; set; } = "";
}

public sealed class Order : Entity
{
    public DateTime Date { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int SupermarketId { get; set; }
    public Supermarket Supermarket { get; set; } = null!;
    public List<OrderDetails> Details { get; set; } = [];
}

public sealed class OrderDetails
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public sealed class OrderInput
{
    [Required, DataType(DataType.Date)]
    public DateTime? Date { get; set; } = DateTime.Today;
    [Required]
    public int? CustomerId { get; set; }
    [Required]
    public int? SupermarketId { get; set; }
    public List<LineInput> Lines { get; set; } = [];
}

public sealed class LineInput
{
    public int ProductId { get; set; }
    [Range(0, 10000)]
    public int Quantity { get; set; }
}
