using CarServiceTracker.DTO;
using CarServiceTracker.Models;

namespace CarServiceTracker.Services;

public interface IMaterialsService
{
    Task<List<MaterialEntity>> GetAllMaterialsAsync();
    Task AddMaterialAsync(Guid id, MaterialDTO model);
    Task UpdateMaterialAsync(MaterialDTO model);
    Task DeleteMaterialAsync(Guid materialEntityId);
}