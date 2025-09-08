using CarServiceTracker.DTO;
using CarServiceTracker.Exceptions;
using CarServiceTracker.Models;
using CarServiceTracker.Repositories;
using MapsterMapper;

namespace CarServiceTracker.Services;

public class ServiceRecordsService(IServiceRecordsRepository serviceRecordsRepository, IMapper mapper, 

    ICarsRepository carsRepository) : IServiceRecordsService
{
    public async Task<List<ServiceRecordEntity>> GetAllServicesAsync()
    {
        return await serviceRecordsRepository.GetAllAsync();
    }

    public async Task AddServiceAsync(Guid id, ServiceRecordDTO model)
    {
        var serviceRecordEntity = mapper.Map<ServiceRecordEntity>(model);
        var carEntity = await carsRepository.GetByIdAsync(id);
        if (carEntity is null)
        {
            throw new EntityNotFoundExeption<CarEntity>(carEntity);
        }
        serviceRecordEntity.CarId = carEntity.CarId;
        await serviceRecordsRepository.AddAsync(serviceRecordEntity);
    }

    public async Task UpdateServiceRecordAsync(ServiceRecordDTO model)
    {
        var serviceRecordEntity = mapper.Map<ServiceRecordEntity>(model);
        await serviceRecordsRepository.UpdateAsync(serviceRecordEntity);
    }

    public async Task DeleteServiceRecordAsync(Guid serviceRecordId)
    {
        await serviceRecordsRepository.DeleteAsync(serviceRecordId);
    }
}