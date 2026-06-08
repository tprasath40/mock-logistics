using DotnetLogistics.Models;

public interface IShippingRepoInterface
{
    public Task<Shipping?> AddAsync(Shipping shippingobj); 
    public Task<bool> SaveChangesAsync();
}
    