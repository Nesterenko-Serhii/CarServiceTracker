using CarServiceTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace CarServiceTracker.Repositories;
public class CarsRepository(CarServiceTrackerDbContext dbContext) : ICarsRepository
{
    public async Task<List<CarEntity>> GetAllAsync()
    {
        return await dbContext.Cars
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<CarEntity?> GetByIdAsync(Guid id)
    {
        return await dbContext.Cars.FindAsync(id);
    }

    public async Task AddAsync(CarEntity carEntity)
    {
        await dbContext.Cars.AddAsync(carEntity);
    }
    
    public async Task UpdateAsync(CarEntity carEntity)
    {
        await dbContext.Cars
            .Where(c => c.CarId == carEntity.CarId)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(c => c.Mark , carEntity.Mark)
                    .SetProperty(c => c.Model, carEntity.Model)
                    .SetProperty(c => c.YearOfProduction, carEntity.YearOfProduction)
                    .SetProperty(c => c.VIN, carEntity.VIN)
                    .SetProperty(c => c.Distance, carEntity.Distance));
    }
    
    public async Task DeleteAsync(Guid carId)
    {
         await dbContext.Cars
            .Where(c => c.CarId == carId)
            .ExecuteDeleteAsync();
    }

    public async Task SaveDataAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}