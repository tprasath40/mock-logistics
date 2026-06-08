using DotnetLogistics.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]

public class ReturnController : ControllerBase
{
    private readonly IReturnRequestService _returnRequestService;


    public ReturnController(IReturnRequestService returnRequestService, IOrderService orderService)
    {
        _returnRequestService = returnRequestService;
        
    }

    [HttpPost("add-return-order")]

    public async Task<IActionResult> addReturnOrder(AddReturnRequestDto addReturnObj)
    {
         var checkOrderReturnStatus = await _returnRequestService.GetReturnRequestByOrderId(addReturnObj.OrderId, true);

            if (checkOrderReturnStatus != null)
                return BadRequest("Return available for only one time");

        return Ok();
    }
}