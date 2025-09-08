using CarServiceTracker.Models;

namespace CarServiceTracker.Repositories;

public interface IServiceRecordsRepository
{
    public Task<List<ServiceRecordEntity>> GetAllAsync();
    public Task<ServiceRecordEntity?> GetByIdAsync(Guid id);
    public Task AddAsync(ServiceRecordEntity serviceRecordEntity);
    public Task UpdateAsync(ServiceRecordEntity serviceRecordEntity);
    public Task DeleteAsync(Guid serviceRecordId);
    public Task SaveDataAsync();
}