using CarServiceTracker.DTO;
using CarServiceTracker.Models;

namespace CarServiceTracker.Services;

public interface ICarsService
{
    Task<List<CarEntity>> GetAllCarsAsync();
    Task AddCarAsync(Guid id, CarDTO model);
    Task UpdateCarAsync(CarDTO model);
    Task DeleteCarAsync(Guid carId);
}