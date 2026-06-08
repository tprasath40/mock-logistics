

using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Numerics;
using Microsoft.Identity.Client;
using System.Text.Json.Serialization;


namespace DotnetLogistics.DTOs
{
    public class CreateOrderDto
    {
        [Required]
        [JsonPropertyName("customer")]
        public string Customer { get; set; } = string.Empty;

        [Required]
        [JsonPropertyName("amount")]

        public int Amount { get; set; }

        [Required]
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int ProductID { get; set; }

        public int Units { get; set; }

    }

    public class PaginationOrderDTO
    {
        [Required]
        [JsonPropertyName("pageSize")]
        public int PageSize { get; set; } = 1;

        [Required]
        [JsonPropertyName("pageNum")]
        public int PageNum { get; set; } = 10;
    }
}
