using CarServiceTracker.DTO;
using CarServiceTracker.Models;

namespace CarServiceTracker.Services;

public interface IRepairWorkTypesService
{
    Task<List<RepairWorkTypeEntity>> GetAllRepairWorkTypesAsync();
    Task AddRepairWorkTypeAsync(Guid id, RepairWorkTypeDTO model);
    Task UpdateRepairWorkTypeAsync(RepairWorkTypeDTO model);
    Task DeleteRepairWorkTypeAsync(Guid repairWorkTypeEntityId);
}