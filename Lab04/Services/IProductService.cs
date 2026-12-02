using Lab04.Models;

namespace Lab04.Services;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<int> AddAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> UpdatePricesAsync(ProductType type, IReadOnlyDictionary<int, decimal> prices);
    Task<bool> DeleteAsync(int id);
    Task<IReadOnlyList<Category>> GetCategoriesAsync();
}
