using CarServiceTracker.Models;

namespace CarServiceTracker.Repositories;

public interface ICarsRepository
{ 
    public Task<List<CarEntity>> GetAllAsync();
    public Task<CarEntity?> GetByIdAsync(Guid id);
    public Task AddAsync(CarEntity carEntity);
    public Task UpdateAsync(CarEntity carEntity);
    public Task DeleteAsync(Guid carId);
    public Task SaveDataAsync();
}