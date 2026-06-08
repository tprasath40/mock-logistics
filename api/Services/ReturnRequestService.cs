using System.Xml.Schema;
using DotnetLogistics.Data;
using DotnetLogistics.DTOs;
using DotnetLogistics.Models;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Any;

public class ReturnRequestService : IReturnRequestService
{
    private readonly ApplicationDbContext _context;

    public ReturnRequestService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ReturnRequest> GetReturnRequest(int Id, bool withTracking)
    {
        if (Id <= 0)
            throw new ArgumentNullException("Invalid id");

        var dynamicQuery = _context.ReturnDetails.AsQueryable();

        if (withTracking)
        {
            dynamicQuery.AsNoTracking();
        }

        var returnDetailObj = await dynamicQuery.FirstOrDefaultAsync(returnObj => returnObj.Id == Id);

        if (returnDetailObj == null)
            throw new ArgumentException("No return data");

        return returnDetailObj;
    }

     public async Task<ReturnRequest> GetReturnRequestByOrderId(int OrderId, bool withTracking)
    {
        if (OrderId <= 0)
            throw new ArgumentNullException("Invalid OrderId");

        var dynamicQuery = _context.ReturnDetails.AsQueryable();

        if (withTracking)
        {
            dynamicQuery.AsNoTracking();
        }

        var returnDetailObj = await dynamicQuery.FirstOrDefaultAsync(returnObj => returnObj.OrderId == OrderId);

        if (returnDetailObj == null)
            throw new ArgumentException("No return data");

        return returnDetailObj;
    }

    public async Task<ReturnRequest> AddReturnRequest(ReturnRequest insertReturnData)
    {
        if (insertReturnData.Id <= 0)
        {
            throw new ArgumentException("No valid id");
        }

        _context.ReturnDetails.Add(insertReturnData);
        await _context.SaveChangesAsync();
        return insertReturnData;
    }

    public async Task<ReturnRequest> UpdateReturnRequest(ReturnRequest updateReturnData)
    {
        if (updateReturnData == null)
            throw new ArgumentNullException("no valid payload");

        if (updateReturnData.Id <= 0)
            throw new ArgumentNullException("No valid id");

        var trackedEntity = new ReturnRequest { Id = updateReturnData.Id };
        _context.ReturnDetails.Attach(trackedEntity);
        if (updateReturnData.Id > 0)
        {
            trackedEntity.OrderId = updateReturnData.OrderId;
            _context.Entry(trackedEntity).Property(entObj => entObj.OrderId).IsModified = true;
        }

        if (!string.IsNullOrWhiteSpace(updateReturnData.RequestReason) || !string.IsNullOrEmpty(updateReturnData.RequestReason))
        {
            trackedEntity.RequestReason = updateReturnData.RequestReason;
            _context.Entry(trackedEntity).Property(entObj => entObj.RequestReason).IsModified = true;
        }



        if (updateReturnData.RequestedAt != default)
        {
            trackedEntity.RequestedAt = updateReturnData.RequestedAt;
            _context.Entry(trackedEntity).Property(entObj => entObj.RequestedAt).IsModified = true;
        }


        if (Enum.IsDefined(typeof(ReturnStatus), updateReturnData.Status))
        {
            trackedEntity.Status = updateReturnData.Status;
            _context.Entry(trackedEntity).Property(entObj => entObj.RequestedAt).IsModified = true;
        }


        await _context.SaveChangesAsync();

        return updateReturnData;
    }
}