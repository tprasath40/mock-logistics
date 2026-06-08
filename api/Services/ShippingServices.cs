using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Xml.Schema;
using DotnetLogistics.Data;
using DotnetLogistics.DTOs;
using DotnetLogistics.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.ObjectPool;


public class ShippingServices : IShippingInterface
{

    // initialize db 

    private readonly ApplicationDbContext _context;
    private readonly IShippingRepoInterface _shippingRepo;


    public ShippingServices(ApplicationDbContext context, IShippingRepoInterface _shippingRepo)
    {
        _context = context;
        _shippingRepo = _shippingRepo;

    }

    public async Task<Shipping> AddToShipping(Shipping shippingobj)
    {
        if (shippingobj == null)
            throw new ArgumentException("No shipping details provided");

        //_context._shippingRepo.Add(shippingobj);
        await _shippingRepo.AddAsync(shippingobj);
        await _shippingRepo.SaveChangesAsync();
        return shippingobj;
    }

    // public async Task<Shipping> UpdateShippingDetails(Shipping updateShippingObj)
    // {
    //     if (updateShippingObj == null)
    //         throw new ArgumentException("No shipping details provided");

    //     var existingShipping = await _context.ShippingDetails.Where(shipObj => shipObj.Id == updateShippingObj.Id).FirstOrDefaultAsync();

    //     if (existingShipping == null)
    //     {
    //         throw new ArgumentNullException("No shipping details found");
    //     }
    //     // Update only properties
    //     existingShipping.Status = updateShippingObj.Status;
    //     existingShipping.Carrier = updateShippingObj.Carrier;
    //     //existingShipping.TrackingNumber = updateShippingObj.TrackingNumber;
    //     existingShipping.EstimatedDelivery = updateShippingObj.EstimatedDelivery;
    //     existingShipping.ShippedDate = updateShippingObj.ShippedDate;
    //     if(!string.IsNullOrEmpty(updateShippingObj.TrackingNumber))
    //     existingShipping.TrackingNumber = updateShippingObj.TrackingNumber;
    //     //_context.ShippingDetails.Update(updateShippingObj);
    //     await _context.SaveChangesAsync();
    //     return updateShippingObj;
    // }

    public async Task<Shipping> UpdateShippingDetails(Shipping updateShippingObj)
    {
        if (updateShippingObj == null || updateShippingObj.Id == 0)
            throw new ArgumentException("Invalid shipping update request");

        bool exists = await _context.ShippingDetails.AnyAsync(s => s.Id == updateShippingObj.Id);

        if (!exists)
            throw new ArgumentException("Shipping record not found");


        // Attach only the Id to tell EF: "This row exists"
        var trackedEntity = new Shipping { Id = updateShippingObj.Id };
        _context.ShippingDetails.Attach(trackedEntity);

        // Update fields only if they are non-null
        if (!string.IsNullOrEmpty(updateShippingObj.TrackingNumber))
        {
            trackedEntity.TrackingNumber = updateShippingObj.TrackingNumber;
            _context.Entry(trackedEntity).Property(s => s.TrackingNumber).IsModified = true;
        }

        // ✅ Enum check — only update if changed
        if (Enum.IsDefined(typeof(ShippingStatus), updateShippingObj.Status))
        {
            trackedEntity.Status = updateShippingObj.Status;
            _context.Entry(trackedEntity).Property(s => s.Status).IsModified = true;
        }

        if (!string.IsNullOrEmpty(updateShippingObj.Carrier))
        {
            trackedEntity.Carrier = updateShippingObj.Carrier;
            _context.Entry(trackedEntity).Property(s => s.Carrier).IsModified = true;
        }

        if (updateShippingObj.ShippedDate != default)
        {
            trackedEntity.ShippedDate = updateShippingObj.ShippedDate;
            _context.Entry(trackedEntity).Property(s => s.ShippedDate).IsModified = true;
        }

        if (updateShippingObj.EstimatedDelivery != default)
        {
            trackedEntity.EstimatedDelivery = updateShippingObj.EstimatedDelivery;
            _context.Entry(trackedEntity).Property(s => s.EstimatedDelivery).IsModified = true;
        }


        await _context.SaveChangesAsync();

        return trackedEntity;
    }


    public async Task<Shipping> GetShippingDetailsByTrackingNumber(string trackingNumber)
    {
        if (string.IsNullOrEmpty(trackingNumber))
            throw new ArgumentException("Not valid trackingNumber");

        var query = _context.ShippingDetails.AsQueryable();
        var shippingInfo = await query.Where(shipObj => shipObj.TrackingNumber == trackingNumber).FirstOrDefaultAsync();

        if (shippingInfo == null)
            throw new ArgumentNullException(nameof(shippingInfo), "No trackking info for this trackking number");

        return shippingInfo;
    }


    public async Task<Shipping> GetShippingDetailsById(int Id)
    {
        if (Id < 0)
        {
            throw new ArgumentException("Not a valid shipping id");
        }

        //var shippinigDetail = await _context.ShippingDetails.FirstAsync(Id); I will come to you later 😡

        var shippingDetail = await _context.ShippingDetails
    .FirstOrDefaultAsync(shipObj => shipObj.Id == Id); //  Clean fix

        // var shippingDetail = await _context.ShippingDetails.Where(shipObj => shipObj.Id == Id).FirstOrDefaultAsync();
        if (shippingDetail == null)
        {
            throw new ArgumentNullException("No shipping details found");
        }
        return shippingDetail;
    }

}