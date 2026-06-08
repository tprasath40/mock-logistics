using DotnetLogistics.Data;
using DotnetLogistics.Models;

public class ShippingRepo: IShippingRepoInterface
{
    private readonly ApplicationDbContext _dbContext;
    public ShippingRepo(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Shipping?> AddAsync(Shipping shippingObj)
    {
        if (shippingObj == null)
            throw new ArgumentException("No shipping details provided");

        _dbContext.ShippingDetails.Add(shippingObj);
        return shippingObj;
    }

    public async Task<bool> SaveChangesAsync()
    {
            return await _dbContext.SaveChangesAsync() > 0;
    }
}