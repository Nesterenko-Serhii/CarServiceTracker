using CarServiceTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace CarServiceTracker.Repositories;

public class MaterialsRepository(CarServiceTrackerDbContext dbContext) : IMaterialsRepository

{
    public async Task<List<MaterialEntity>> GetAllAsync()
    {
        return await dbContext.Materials
            .AsQueryable()
            .ToListAsync();
    }

    public async Task AddAsync(MaterialEntity materialEntity)
    {
        await dbContext.Materials.AddAsync(materialEntity); 
    }
    
    public async Task UpdateAsync(MaterialEntity materialEntity)
    {
        await dbContext.Materials
            .Where(m => m.MaterialId == materialEntity.MaterialId)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(m => m.MaterialName, materialEntity.MaterialName)
                    .SetProperty(m => m.Description, materialEntity.Description)
                    .SetProperty(m => m.Cost, materialEntity.Cost));
    }
    
    public async Task DeleteAsync(Guid materialId)
    {
        await dbContext.Materials
            .Where(m => m.MaterialId == materialId)
            .ExecuteDeleteAsync();
    }

    public async Task SaveDataAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}