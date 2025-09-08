using CarServiceTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace CarServiceTracker.Repositories;

public class ServiceRecordsRepository(CarServiceTrackerDbContext dbContext) : IServiceRecordsRepository
{
    public async Task<List<ServiceRecordEntity>> GetAllAsync()
    {

        return await dbContext.ServiceRecords
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<ServiceRecordEntity?> GetByIdAsync(Guid id)
    {
        return await dbContext.ServiceRecords
            .FirstOrDefaultAsync(s => s.ServiceRecordId == id);
    }

    public async Task AddAsync(ServiceRecordEntity serviceRecordEntity)
    {
        await dbContext.ServiceRecords.AddAsync(serviceRecordEntity);
    }

    public async Task UpdateAsync(ServiceRecordEntity serviceRecordEntity)
    {
        await dbContext.ServiceRecords
            .Where(s => s.ServiceRecordId == serviceRecordEntity.ServiceRecordId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.ServiceStation, serviceRecordEntity.ServiceStation)
                .SetProperty(r => r.Description, serviceRecordEntity.Description)
                .SetProperty(r => r.TotalCost, serviceRecordEntity.TotalCost)
                .SetProperty(r => r.RepairWorkNames, serviceRecordEntity.RepairWorkNames)
                .SetProperty(r => r.Materials, serviceRecordEntity.Materials)
                );
    }

    public async Task DeleteAsync(Guid serviceRecordId)
    {
        await dbContext.ServiceRecords
            .Where(s => s.ServiceRecordId == serviceRecordId)
            .ExecuteDeleteAsync();
    }
    public async Task SaveDataAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}