using DotnetLogistics.DTOs;
using DotnetLogistics.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.ObjectPool;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ShippingController : ControllerBase
{
    private readonly IShippingInterface _shippingService;

    public ShippingController(IShippingInterface shippingInterface, IShippingRepoInterface _shippingRepo)
    {
        _shippingService = shippingInterface;
        _shippingRepo = _shippingRepo;
    }

    [HttpPost("add-shipping")]
    public async Task<IActionResult> AddToShipping([FromBody] AddToShippingDto addToShippingPayload)
    {
        if (!ModelState.IsValid)
        {
            //return BadRequest(ModelState);
        return BadRequest(ApiResponse.Fail("Invalid payload", 400));
        }
        if (addToShippingPayload == null)
        {
        return BadRequest(ApiResponse.Fail("Payload is null", 400));
        }

        var newShippingDetailObj = new Shipping
        {
            OrderId = addToShippingPayload.OrderId,
            TrackingNumber = addToShippingPayload.TrackingNumber,
            Carrier = addToShippingPayload.Carrier,
            ShippedDate = addToShippingPayload.ShippedDate,
            EstimatedDelivery = addToShippingPayload.EstimatedDelivery,
            Status = ShippingStatus.Pending
        };

        await _shippingService.AddToShipping(newShippingDetailObj);
    return Ok(ApiResponse.SuccessResponse("Shipment successfully placed", newShippingDetailObj));
        //return Ok("shipment succesfully placed");
    }

    [HttpPut("update-shipping")]
    public async Task<IActionResult> UpdateShippingStatus([FromBody] UpdateShippingDto updateShippingPayload)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var newShippingDetailObj = new Shipping
        {
            Id = updateShippingPayload.id, // 🛠️ This is important!
            Carrier = updateShippingPayload.Carrier,
            ShippedDate = updateShippingPayload.ShippedDate,
            EstimatedDelivery = updateShippingPayload.EstimatedDelivery,
            Status = ShippingStatus.Pending
        };

        // if (updateShippingPayload.ShipmentStatus == "shipped")
        // {
        //     newShippingDetailObj.Status = ShippingStatus.Shipped;
        // }

        // if (updateShippingPayload.ShipmentStatus == "delevered")
        // {
        //     newShippingDetailObj.Status = ShippingStatus.Delivered;
        // }
        // if (updateShippingPayload.ShipmentStatus == "cancel")
        // {
        //     newShippingDetailObj.Status = ShippingStatus.Cancelled;
        // }

        switch (updateShippingPayload.ShipmentStatus?.ToLower())
        {
            case "shipped": newShippingDetailObj.Status = ShippingStatus.Shipped; break;
            case "delivered": newShippingDetailObj.Status = ShippingStatus.Delivered; break;
            case "cancel": newShippingDetailObj.Status = ShippingStatus.Cancelled; break;
            default: newShippingDetailObj.Status = ShippingStatus.Pending; break;
        }

        await _shippingService.UpdateShippingDetails(newShippingDetailObj);
        return Ok("shipment updated");

    }

    [HttpGet("get-shipment-by-trackingnumber")]
    public async Task<IActionResult> getShipmentDetailByTrackNumber([FromQuery] string trackingNumber)
    {
        if (trackingNumber == null)
        {
            return BadRequest("trackingNumber is null");
        }

        var shipment = await _shippingService.GetShippingDetailsByTrackingNumber(trackingNumber);

        return Ok(shipment);
    }


    [HttpGet("get-shipment-by-id")]
    public async Task<IActionResult> getShipmentDetailById([FromQuery] int id)
    {


        var shipment = await _shippingService.GetShippingDetailsById(id);

        return Ok(shipment);
    }


}


// {
//   "success": false,
//   "data": null,
//   "error": {
//     "code": "DUPLICATE",
//     "message": "Shipment already exists"
//   }
// }