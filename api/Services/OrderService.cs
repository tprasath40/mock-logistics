
using DotnetLogistics.Data;
using DotnetLogistics.Models;


public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Order> CreateOrderAsync(Order newOrder)
    {
        _context.userOrders.Add(newOrder);
        await _context.SaveChangesAsync();
        return newOrder;
    }
}

