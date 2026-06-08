


namespace DotnetLogistics.Models;


public class Order
{
    public int Id { get; set; }
    public string Customer { get; set; } = string.Empty;
    public int Amount { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // 👇 Foreign Key
    public int RegisteredUserId { get; set; }
    public int ProductID { get; set; }

    public int Units { get; set; }


    // 👇 Navigation Property
    public User? RegisteredUser { get; set; }
    public Product? OrderedProdcut { get; set; }
}
