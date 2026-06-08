namespace DotnetLogistics.Models;

public enum ReturnStatus
{
    Requested,
    Accepted,
    Initiated,
    Completed,
    Failed
}
public class ReturnRequest
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string RequestReason { get; set; }
    public DateTime RequestedAt { get; set; }
    public ReturnStatus Status { get; set; } = ReturnStatus.Requested;
    public Order Order { get; set; }

}