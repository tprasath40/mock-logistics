using System.Linq.Expressions;
using System.Xml.Schema;
using DotnetLogistics.Data;
using DotnetLogistics.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.ObjectPool;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Product> AddProductAsync(Product product)
    {
        _context.InventoryProduct.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateProductAsync(Product product)
    {
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product), "Product object cannot be null");
        }

        if (product.Id <= 0)
        {
            throw new ArgumentException("Product ID is invalid");
        }

        _context.InventoryProduct.Update(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> GetProductByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid product ID");
        }


        var product = await _context.InventoryProduct.FindAsync(id);
        if (product == null)
        {
            throw new Exception("Product not found");
        }
        return product;
    }

    public async Task<List<Product>> GetAllProductAsync()
    {
        Console.WriteLine("in prod get");
        return await _context.InventoryProduct.ToListAsync();
    }

    public async Task<List<Product>> GetProductByCategoryNameAsync(string categoryName)
    {
        var query = _context.InventoryProduct.AsQueryable();
        if (!string.IsNullOrEmpty(categoryName))
        {
            query = query.Where(prodObj => prodObj.Category == categoryName);
        }
        return await query.OrderByDescending(p => p.Id).ToListAsync();
    }

    public async Task<bool> IsProductExist(string productName)
    {
        var query = _context.InventoryProduct.AsQueryable();
        if (!string.IsNullOrEmpty(productName))
        {
            query = query.Where(prodObj => prodObj.Name == productName);
        }
        return await query.AnyAsync();
    }

    public async Task<bool> DeleteProductById(int id)
    {
        var lookupProduct = await _context.InventoryProduct.FindAsync(id);
        if (lookupProduct == null)
        {
            return false;
        }
        _context.InventoryProduct.Remove(lookupProduct);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> getProductCount()
    {
        return await _context.InventoryProduct.CountAsync();
    }

    public Task<bool> DeleteProductById(string productName)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Product>> GetProductByName(string? productName)
    {
        var query = _context.InventoryProduct.AsQueryable();
        if (!string.IsNullOrEmpty(productName))
        {
            query = query.Where(prodObj => prodObj.Category == productName);
        }
        return await query.OrderByDescending(p => p.Id).ToListAsync();
    }

    public async Task<Product> AvailableProductStockCount(int Id)
    {
        if (Id <= 0)
        {
            throw new ArgumentException("Invalid product ID");
        }
        var getSelectedOrderInfo = await _context.InventoryProduct.FindAsync(Id);

        if (getSelectedOrderInfo == null)
        {
            throw new ArgumentNullException(nameof(getSelectedOrderInfo), "Selected Product object cannot be null");
        }
        return getSelectedOrderInfo;
    }

    public async Task<int> UpdateStockQuantity(int Id, int orderedCount)
    {

        if (Id <= 0)
        {
            throw new ArgumentException("Invalid product ID");
        }
        var getSelectedOrderInfo = await _context.InventoryProduct.FindAsync(Id);

        if (getSelectedOrderInfo == null)
        {
            throw new ArgumentNullException(nameof(getSelectedOrderInfo), "Selected Product object cannot be null");
        }

        var availableCount = getSelectedOrderInfo.Stock - orderedCount;
        getSelectedOrderInfo.Stock = availableCount;

        if (availableCount >= 0)
        {
            _context.InventoryProduct.Update(getSelectedOrderInfo);
            await _context.SaveChangesAsync();
        }
        if (orderedCount > getSelectedOrderInfo.Stock)
             throw new InvalidOperationException("Not enough stock available.");
        return availableCount;
    }
}