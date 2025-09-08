using CarServiceTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace CarServiceTracker.Repositories;

public class RepairWorkTypesRepository(CarServiceTrackerDbContext dbContext) : IRepairWorkTypesRepository
{
    public async Task<List<RepairWorkTypeEntity>> GetAllAsync()
    {
        return await dbContext.RepairWorkTypes
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(RepairWorkTypeEntity repairWorkTypeEntity)
    {
        await dbContext.RepairWorkTypes.AddAsync(repairWorkTypeEntity);
    }
    
    public async Task UpdateAsync(RepairWorkTypeEntity repairWorkTypeEntity)
    {
        await dbContext.RepairWorkTypes
            .Where(r => 
                r.RepairWorkTypeId == repairWorkTypeEntity.RepairWorkTypeId)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(r => r.TaskName, repairWorkTypeEntity.TaskName)
                    .SetProperty(r => r.Description, repairWorkTypeEntity.Description)
                    .SetProperty(r => r.Cost, repairWorkTypeEntity.Cost));
    }
    
    public async Task DeleteAsync(Guid repairWorkTypeId)
    {
        await dbContext.RepairWorkTypes
            .Where(r => r.RepairWorkTypeId == repairWorkTypeId)
            .ExecuteDeleteAsync();
    }

    public async Task SaveDataAsync()
    {
        await dbContext.SaveChangesAsync();
    } 
}