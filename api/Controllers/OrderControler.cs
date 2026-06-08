

using DotnetLogistics.Data;
using DotnetLogistics.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DotnetLogistics.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class orderController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IOrderService _orderService;

    private readonly IProductService _productService;

    //creating constructor

    public orderController(ApplicationDbContext context, IOrderService orderService, IProductService productService)
    {
        _context = context;
        _orderService = orderService;
        _productService = productService;
    }


    [HttpPost("create-order")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto createOrderPayload)
    {
        Console.WriteLine("🔥 Hit the createOrder endpoint");
        Console.WriteLine("💡 Incoming Order Payload:");
        Console.WriteLine($"Customer: {createOrderPayload.Customer}");
        Console.WriteLine($"Amount: {createOrderPayload.Amount}");
        Console.WriteLine($"Status: {createOrderPayload.Status}");

        if (!ModelState.IsValid)
        {
            Console.WriteLine("❌ ModelState is not valid!");
            foreach (var modelError in ModelState)
            {
                Console.WriteLine($"❌ {modelError.Key}: {string.Join(", ", modelError.Value.Errors.Select(e => e.ErrorMessage))}");
            }

            return BadRequest(ModelState); // This will return exact errors to frontend
        }

        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
        int userId = int.Parse(userIdClaim.Value);

        var selectedProduct = await _productService.AvailableProductStockCount(createOrderPayload.ProductID);

        if (selectedProduct.Stock < 0)
        {
            return BadRequest("Invalid order");
        }

        var newOrder = new Order
        {
            //Id = new Random().Next(1000, 9999),
            Customer = createOrderPayload.Customer,
            //Amount = selectedProduct.Price * createOrderPayload.Units,
            Status = createOrderPayload.Status,
            CreatedAt = DateTime.Now,
            RegisteredUserId = userId,
            ProductID = createOrderPayload.ProductID,
            Units = createOrderPayload.Units
        };
        await _orderService.CreateOrderAsync(newOrder);
        await _productService.UpdateStockQuantity(createOrderPayload.ProductID, createOrderPayload.Units);

        return Ok("Order succesfully placed");
}

    [HttpGet("all-orders")]
    [AuthorizeRole("Admin")]
public async Task<IActionResult> GetAllOrders([FromQuery] PaginationOrderDTO paginationOrderDTO)
{
    Console.WriteLine("📦 Fetching all orders...");
    Console.WriteLine(paginationOrderDTO.PageNum);
    Console.WriteLine(paginationOrderDTO.PageSize);

    var skip = (paginationOrderDTO.PageNum - 1) * paginationOrderDTO.PageSize;



    var orders = await _context.userOrders.Skip(skip).Take(paginationOrderDTO.PageSize)
        .OrderByDescending(o => o.CreatedAt)
        .ToListAsync();

    return Ok(orders);

}

[HttpGet("my-orders")]
public async Task<IActionResult> GetMyOrders()
{
    // 🔍 Extract User ID from JWT Claims
    var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

    if (userIdClaim == null)
    {
        return Unauthorized("User ID not found in token.");
    }

    int userId = int.Parse(userIdClaim.Value);

    Console.WriteLine($"🔐 Fetching orders for user ID: {userId}");

    var userOrders = await _context.userOrders
        .Where(o => o.RegisteredUserId == userId)
        .OrderByDescending(o => o.CreatedAt)
        .ToListAsync();

    return Ok(userOrders);

}

}



