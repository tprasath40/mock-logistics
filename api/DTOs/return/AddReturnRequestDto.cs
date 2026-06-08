using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DotnetLogistics.DTOs;

public class AddReturnRequestDto
{
    [Required]
    [JsonPropertyName("orderId")]
    public int OrderId;
    [Required]
    [JsonPropertyName("requestReason")]
    public string RequestReason = string.Empty;

}