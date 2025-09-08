using CarServiceTracker.DTO;
using CarServiceTracker.Exceptions;
using CarServiceTracker.Models;
using CarServiceTracker.Repositories;
using MapsterMapper;

namespace CarServiceTracker.Services;

public class MaterialsService(IMaterialsRepository materialsRepository, IMapper mapper, 
    IServiceRecordsRepository serviceRecordsRepository ) : IMaterialsService
{
    public async Task<List<MaterialEntity>> GetAllMaterialsAsync()
    {
        return await materialsRepository.GetAllAsync();
    }

    public async Task AddMaterialAsync(Guid id, MaterialDTO model)
    {
        var materialEntity = mapper.Map<MaterialEntity>(model);
        
        var serviceRecordEntity = await serviceRecordsRepository.GetByIdAsync(id);
        if (serviceRecordEntity is null)
        {
            throw new EntityNotFoundExeption<ServiceRecordEntity>(serviceRecordEntity);
        }

        materialEntity.ServiceRecordId = serviceRecordEntity.ServiceRecordId;
        await materialsRepository.AddAsync(materialEntity);
    }

    public async Task UpdateMaterialAsync(MaterialDTO model)
    {
        var materialEntity = mapper.Map<MaterialEntity>(model);
        await materialsRepository.UpdateAsync(materialEntity);
    }

    public async Task DeleteMaterialAsync(Guid materialEntityId)
    {
        await materialsRepository.DeleteAsync(materialEntityId);
    }
}