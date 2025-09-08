using CarServiceTracker.DTO;
using CarServiceTracker.Models;

namespace CarServiceTracker.Services;

public interface IServiceRecordsService
{
    Task<List<ServiceRecordEntity>> GetAllServicesAsync();
    Task AddServiceAsync(Guid id, ServiceRecordDTO model);
    Task UpdateServiceRecordAsync(ServiceRecordDTO model);
    Task DeleteServiceRecordAsync(Guid serviceRecordId);
}