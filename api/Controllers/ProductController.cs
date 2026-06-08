
using DotnetLogistics.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


[ApiController]
[Route("api/[controller]")]

public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetProducts()
    {
        var productList = await _productService.GetAllProductAsync();
        if (productList.Count == 0)
        {
            return NotFound("No products found");
        }

        return Ok(productList);
    }
}
