using CarServiceTracker.DTO;
using CarServiceTracker.Exceptions;
using CarServiceTracker.Models;
using CarServiceTracker.Repositories;
using MapsterMapper;

namespace CarServiceTracker.Services;

public class CarsService(ICarsRepository carsRepository, IMapper mapper, IUsersRepository usersRepository) : ICarsService
{
    public async Task<List<CarEntity>> GetAllCarsAsync()
    {
        return await carsRepository.GetAllAsync();
    }
    public async Task AddCarAsync(Guid id, CarDTO model)
    {
        var carEntity = mapper.Map<CarEntity>(model);

        var userEntity = await usersRepository.GetUserByIdAsync(id);
        if (userEntity is null)
        {
            throw new EntityNotFoundExeption<UserEntity>(userEntity);
        }
        carEntity.UserId = userEntity.Id;
        await carsRepository.AddAsync(carEntity);
    }

    public async Task UpdateCarAsync(CarDTO model)
    {
        var carEntity = mapper.Map<CarEntity>(model);
        await carsRepository.UpdateAsync(carEntity);
    }

    public async Task DeleteCarAsync(Guid carId)
    {
        await carsRepository.DeleteAsync(carId);
    }
}