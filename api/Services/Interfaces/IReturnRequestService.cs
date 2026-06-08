using DotnetLogistics.Models;

public interface IReturnRequestService
{
    public Task<ReturnRequest> GetReturnRequest(int Id, bool withTrackin);

    public Task<ReturnRequest> AddReturnRequest(ReturnRequest insertReturnData);

    public Task<ReturnRequest> UpdateReturnRequest(ReturnRequest updateReturnData);

    public  Task<ReturnRequest> GetReturnRequestByOrderId(int OrderId, bool withTracking); 


}