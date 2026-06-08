using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using DotnetLogistics.Models;

namespace DotnetLogistics.DTOs
{
    public class AddToShippingDto
    {
        [Required]
        [JsonPropertyName("orderId")]
        public int OrderId { get; set; }
        [Required]
        [JsonPropertyName("trackingNumber")]
        public string TrackingNumber { get; set; } = string.Empty;
        [Required]
        [JsonPropertyName("carrier")]
        public string Carrier { get; set; } = string.Empty;
        [Required]
        [JsonPropertyName("shippedDate")]
        public DateTime ShippedDate { get; set; }
        [Required]
        [JsonPropertyName("estimatedDelivery")]
        public DateTime EstimatedDelivery { get; set; }
    }
}