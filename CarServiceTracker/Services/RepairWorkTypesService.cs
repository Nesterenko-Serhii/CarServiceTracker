using CarServiceTracker.DTO;
using CarServiceTracker.Exceptions;
using CarServiceTracker.Models;
using CarServiceTracker.Repositories;
using MapsterMapper;

namespace CarServiceTracker.Services;

public class RepairWorkTypesService(IRepairWorkTypesRepository repairWorkTypesRepository, IMapper mapper, 
    IServiceRecordsRepository serviceRecordsRepository) : IRepairWorkTypesService
{
    public async Task<List<RepairWorkTypeEntity>> GetAllRepairWorkTypesAsync()
    {
        return await repairWorkTypesRepository.GetAllAsync();
    }

    public async Task AddRepairWorkTypeAsync(Guid id, RepairWorkTypeDTO model)
    {
        var repairWorkEntity = mapper.Map<RepairWorkTypeEntity>(model);
        var serviceRecordEntity = await serviceRecordsRepository.GetByIdAsync(id);
        if (serviceRecordEntity is null)
        {
            throw new EntityNotFoundExeption<ServiceRecordEntity>(serviceRecordEntity);
        }
        repairWorkEntity.ServiceRecordId = serviceRecordEntity.ServiceRecordId;
        await repairWorkTypesRepository.AddAsync(repairWorkEntity);
    }

    public async Task UpdateRepairWorkTypeAsync(RepairWorkTypeDTO model)
    {
        var repairWorkEntity = mapper.Map<RepairWorkTypeEntity>(model);
        await repairWorkTypesRepository.UpdateAsync(repairWorkEntity);
    }

    public async Task DeleteRepairWorkTypeAsync(Guid repairWorkTypeEntityId)
    {
        await repairWorkTypesRepository.DeleteAsync(repairWorkTypeEntityId);
    }
}