using DotnetLogistics.Models;

public interface IProductService
{
    Task<Product> AddProductAsync(Product product);
    Task<Product> UpdateProductAsync(Product product);
    Task<Product> GetProductByIdAsync(int id);
    Task<List<Product>> GetAllProductAsync();
    Task<List<Product>> GetProductByCategoryNameAsync(string categoryName);
    Task<bool> IsProductExist(string productName);
    Task<bool> DeleteProductById(string productName);
    Task<int> getProductCount();
    Task<List<Product>> GetProductByName(string? stringName);

    Task<int> UpdateStockQuantity(int id, int orderedCount);
    Task<Product> AvailableProductStockCount(int Id);

}