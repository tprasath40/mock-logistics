using DotnetLogistics.Models;

public interface IOrderService
{
    public Task<Order> CreateOrderAsync(Order newOrder);
}