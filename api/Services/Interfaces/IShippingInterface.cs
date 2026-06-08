using DotnetLogistics.Models;
using Microsoft.AspNetCore.Mvc;

public interface IShippingInterface
{
    public Task<Shipping> AddToShipping(Shipping shipping);
    public Task<Shipping> UpdateShippingDetails(Shipping shipping);
    public Task<Shipping> GetShippingDetailsByTrackingNumber(string trackingNumber);
    public Task<Shipping> GetShippingDetailsById(int Id);
}