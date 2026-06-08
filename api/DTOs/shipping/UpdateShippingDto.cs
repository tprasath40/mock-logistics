using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
public class UpdateShippingDto
{
    [Required]
    public int id { get; set; }

    [JsonPropertyName("carrier")]
    public string Carrier { get; set; } = string.Empty;
    [JsonPropertyName("shippedDate")]
    public DateTime ShippedDate { get; set; }
    [JsonPropertyName("estimatedDelivery")]
    public DateTime EstimatedDelivery { get; set; }
    [JsonPropertyName("shipmentStatus")]
    public string ShipmentStatus { get; set; }
    
    public string? TrackingNumber { get; set; }

}