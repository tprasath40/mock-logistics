namespace DotnetLogistics.Models
{
    public enum ShippingStatus
    {
        Pending,
        Shipped,
        Delivered,
        Cancelled
    }

    public class Shipping
    {
    

        public int Id { get; set; }
        //FK
        public int OrderId { get; set; }
        public string TrackingNumber { get; set; } = string.Empty;
        public string Carrier { get; set; } = string.Empty;
        public DateTime ShippedDate { get; set; }
        public DateTime EstimatedDelivery { get; set; }
        public ShippingStatus Status { get; set; } = ShippingStatus.Shipped;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        //navigation prop
        public Order Order { get; set; }
    }
}