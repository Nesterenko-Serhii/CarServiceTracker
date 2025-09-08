using CarServiceTracker.DTO;
using CarServiceTracker.Exceptions;
using CarServiceTracker.Models;
using CarServiceTracker.Repositories;
using CarServiceTracker.Services;
using FluentAssertions;
using Moq;

namespace CarServiceTracker.Tests;

public class CarServiceTests
{
    private readonly Mock<ICarsRepository> _carRepositoryMock;
    private readonly Mock<IUsersRepository> _userRepositoryMock;
    private readonly CarsService _carsService;

    public CarServiceTests()
    {
        _carRepositoryMock = new Mock<ICarsRepository>();
        _userRepositoryMock = new Mock<IUsersRepository>();
        _carsService = new CarsService(_carRepositoryMock.Object, new MapsterMapper.Mapper(), _userRepositoryMock.Object);
    }

    [Fact]
    public async Task GetAllCarsAsync_ShouldReturnAllCars_WhenCarsExist()
    {
        // Arrange
        var cars = new List<CarEntity>
        {
            new () {CarId = Guid.NewGuid(), Mark = Mark.BMW, Model = "330i", YearOfProduction = 2017},
            new () {CarId = Guid.NewGuid(), Mark = Mark.Audi, Model = "A4", YearOfProduction = 2017}
        };
        _carRepositoryMock.Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(cars);
        // Act

        var result = await _carsService.GetAllCarsAsync();
        
        // Assert
        result.Should().BeEquivalentTo(cars);
        _carRepositoryMock.Verify(repo => repo.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task AddCarAsync_ShouldAddCar_WhenUserExist()
    {
        // Act
        var userId = Guid.NewGuid();
        
        var carDto = new CarDTO
        {
            CarId = Guid.NewGuid(),
            Mark = "BMW",
            Model = "330i",
            YearOfProduction = 2017,
            VIN = "12345678",
            Distance = 1000
        };

        var carEntity = new CarEntity
        {
            CarId = carDto.CarId,
            Mark = (Mark)Enum.Parse(typeof(Mark), carDto.Mark),
            Model = carDto.Model,
            YearOfProduction = carDto.YearOfProduction,
            VIN = carDto.VIN,
            Distance = carDto.Distance
        };

        var userEntity = new UserEntity
        {
            Id = userId,
            UserName = "test-user",
            Email = "test@test.com",
        };
        
        _userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId))
            .ReturnsAsync(userEntity);
        _carRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<CarEntity>()))
            .Returns(Task.CompletedTask);
        
       // Act
       await _carsService.AddCarAsync(userId, carDto);
       
       // Assert
       _carRepositoryMock.Verify(repo => repo.AddAsync(It.
           Is<CarEntity>(c => c.UserId == userId)), 
           Times.Once);
       _userRepositoryMock.Verify(repo => repo.GetUserByIdAsync(userId),
           Times.Once);
    }
    [Fact]
    public async Task AddCarAsync_ThrowException_WhenUserDoesNotExist()
    {
        // Act
        var userId = Guid.NewGuid();
        
        var carDto = new CarDTO
        {
            CarId = Guid.NewGuid(),
            Mark = "BMW",
            Model = "330i",
            YearOfProduction = 2017,
            VIN = "12345678",
            Distance = 1000
        };
        
        _userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId))
            .ReturnsAsync((UserEntity?)null);
        
        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundExeption<UserEntity>>(() => _carsService.AddCarAsync(userId, carDto));
    } 
    
    [Fact]
    public async Task UpdateCarAsync_ShouldUpdateCar_WhenCarExists()
    {
        // Arrange
        var carDto = new CarDTO
        {
            CarId = Guid.NewGuid(),
            Mark = "BMW",
            Model = "330i",
            YearOfProduction = 2017,
            VIN = "12345678",
            Distance = 1000
        };
        
        // Act
        await _carsService.UpdateCarAsync(carDto);
        
        // Assert
        _carRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<CarEntity>()), 
            Times.Once);
    }
    
    [Fact]
    public async Task DeleteCarAsync_ShouldDeleteCar_WhenCarExist()
    {
        // Arrange
        var carId = Guid.NewGuid();
        
        // Act
        await _carsService.DeleteCarAsync(carId);
        
        // Assert
        _carRepositoryMock.Verify(repo => repo.DeleteAsync(It.IsAny<Guid>()), 
            Times.Once);
    }
}