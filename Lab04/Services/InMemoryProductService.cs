using Lab04.Models;

namespace Lab04.Services;

public sealed class ProductStore
{
    internal readonly object Gate = new();
    internal readonly IReadOnlyList<Category> Categories = Array.AsReadOnly(new[]
    {
        new Category(1, "Books"), new Category(2, "Electronics")
    });
    internal readonly Dictionary<int, Product> Products = new()
    {
        [1] = new() { Id = 1, Name = "C# Handbook", Price = 450, CategoryId = 1, Type = ProductType.Toy },
        [2] = new() { Id = 2, Name = "USB Keyboard", Price = 800, CategoryId = 2, Type = ProductType.Technique }
    };
    internal int LastId = 2;
}

public sealed class InMemoryProductService(ProductStore store) : IProductService
{
    public Task<IReadOnlyList<Product>> GetAllAsync()
    {
        lock (store.Gate)
            return Task.FromResult<IReadOnlyList<Product>>(store.Products.Values.OrderBy(p => p.Id).Select(Copy).ToArray());
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        lock (store.Gate)
            return Task.FromResult(store.Products.TryGetValue(id, out var product) ? Copy(product) : null);
    }

    public Task<int> AddAsync(Product product)
    {
        lock (store.Gate)
        {
            var id = ++store.LastId;
            store.Products.Add(id, product with { Id = id });
            return Task.FromResult(id);
        }
    }

    public Task<bool> UpdateAsync(Product product)
    {
        lock (store.Gate)
        {
            if (!store.Products.ContainsKey(product.Id))
                return Task.FromResult(false);
            store.Products[product.Id] = product with { };
            return Task.FromResult(true);
        }
    }

    public Task<bool> UpdatePricesAsync(ProductType type, IReadOnlyDictionary<int, decimal> prices)
    {
        lock (store.Gate)
        {
            var matching = store.Products.Values.Where(p => p.Type == type).ToArray();
            if (matching.Length != prices.Count || matching.Any(p => !prices.ContainsKey(p.Id)) ||
                prices.Values.Any(price => price < 0 || price > 100000))
                return Task.FromResult(false);

            foreach (var product in matching)
                store.Products[product.Id] = product with { Price = prices[product.Id] };
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteAsync(int id)
    {
        lock (store.Gate)
            return Task.FromResult(store.Products.Remove(id));
    }

    public Task<IReadOnlyList<Category>> GetCategoriesAsync() => Task.FromResult(store.Categories);
    private Product Copy(Product p) => p with { Category = store.Categories.FirstOrDefault(c => c.Id == p.CategoryId) };
}
