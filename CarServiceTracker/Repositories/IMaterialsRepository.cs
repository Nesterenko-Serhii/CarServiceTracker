using CarServiceTracker.Models;

namespace CarServiceTracker.Repositories;

public interface IMaterialsRepository
{
    public Task<List<MaterialEntity>> GetAllAsync();
    public Task AddAsync(MaterialEntity materialEntity);
    public Task UpdateAsync(MaterialEntity materialEntity);

    public Task DeleteAsync(Guid materialId);
  
    public Task SaveDataAsync();
}