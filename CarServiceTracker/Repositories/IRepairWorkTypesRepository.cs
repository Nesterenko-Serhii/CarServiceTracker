using CarServiceTracker.Models;

namespace CarServiceTracker.Repositories;

public interface IRepairWorkTypesRepository
{
    public Task<List<RepairWorkTypeEntity>> GetAllAsync();
    public Task AddAsync(RepairWorkTypeEntity repairWorkTypeEntity);
    public Task UpdateAsync(RepairWorkTypeEntity repairWorkTypeEntity);
    public Task DeleteAsync(Guid repairWorkTypeId);
    public Task SaveDataAsync();
}