using CarServiceTracker.DTO;
using CarServiceTracker.Exceptions;
using CarServiceTracker.Models;
using CarServiceTracker.Repositories;
using CarServiceTracker.Services;
using FluentAssertions;
using Moq;

namespace CarServiceTracker.Tests;

public class ServiceRecordsServiceTests
{
    private readonly Mock<ICarsRepository> _carRepositoryMock;
    private readonly Mock<IServiceRecordsRepository> _serviceRecordsRepositoryMock;
    private readonly ServiceRecordsService _serviceRecordsService;

    public ServiceRecordsServiceTests()
    {
        _carRepositoryMock = new Mock<ICarsRepository>(); 
        _serviceRecordsRepositoryMock = new Mock<IServiceRecordsRepository>();
        _serviceRecordsService = new ServiceRecordsService(_serviceRecordsRepositoryMock.Object, new MapsterMapper.Mapper(), _carRepositoryMock.Object);
    }

    [Fact]
    public async Task GetAllServiceRecordsAsync_ShouldReturnAllServiceRecords_WhenServiceRecordsExist()
    {
        // Arrange
        var serviceRecords = new List<ServiceRecordEntity>
        {
            new () {ServiceRecordId = Guid.NewGuid(), ServiceStation = "test-station", ServiceDate = DateTime.Now, Description = "test-description"},
            new () {ServiceRecordId = Guid.NewGuid(), ServiceStation = "test-station-2", ServiceDate = DateTime.Now, Description = "test-description-2"}
        };
        _serviceRecordsRepositoryMock.Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(serviceRecords);
        // Act

        var result = await _serviceRecordsService.GetAllServicesAsync();
        
        // Assert
        result.Should().BeEquivalentTo(serviceRecords);
        _serviceRecordsRepositoryMock.Verify(repo => repo.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task AddServiceRecordAsync_ShouldAddServiceRecord_WhenCarExist()
    {
        // Act
        var carId = Guid.NewGuid();

        var serviceRecord = new ServiceRecordDTO()
        {
            ServiceRecordId = Guid.NewGuid(),
            ServiceStation = "test-station",
            Description = "test-description",
            TotalCost = 100
        };

        var serviceRecordEntity = new ServiceRecordEntity()
        {
            ServiceRecordId = serviceRecord.ServiceRecordId,
            ServiceStation = serviceRecord.ServiceStation,
            ServiceDate = DateTime.Now,
            Description = serviceRecord.Description,
            TotalCost = serviceRecord.TotalCost
        };

        var carEntity = new CarEntity()
        {
            CarId = carId,
        };
        
        _carRepositoryMock.Setup(repo => repo.GetByIdAsync(carId))
            .ReturnsAsync(carEntity);
        _serviceRecordsRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<ServiceRecordEntity>()))
            .Returns(Task.CompletedTask);
        
       // Act
       await _serviceRecordsService.AddServiceAsync(carId, serviceRecord);
       
       // Assert
       _serviceRecordsRepositoryMock.Verify(repo => repo.AddAsync(It.
           Is<ServiceRecordEntity>(c => c.CarId == carId)), 
           Times.Once);
       _carRepositoryMock.Verify(repo => repo.GetByIdAsync(carId),
           Times.Once);
    }
    [Fact]
    public async Task AddServiceRecordAsync_ThrowException_WhenCarDoesNotExist()
    {
        // Act
        var carId = Guid.NewGuid();
        
        var serviceRecord = new ServiceRecordDTO()
        {
            ServiceRecordId = Guid.NewGuid(),
            ServiceStation = "test-station",
            Description = "test-description",
            TotalCost = 100
        };
        
        _carRepositoryMock.Setup(repo => repo.GetByIdAsync(carId))
            .ReturnsAsync((CarEntity?)null);
        
        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundExeption<CarEntity>>(() => _serviceRecordsService.AddServiceAsync(carId, serviceRecord));
    } 
    
    [Fact]
    public async Task UpdateServiceRecordAsync_ShouldUpdateServiceRecord_WhenServiceRecordExists()
    {
        // Arrange
        var serviceRecord = new ServiceRecordDTO()
        {
            ServiceRecordId = Guid.NewGuid(),
            ServiceStation = "test-station",
            Description = "test-description",
            TotalCost = 100
        };
        
        // Act
        await _serviceRecordsService.UpdateServiceRecordAsync(serviceRecord);
        
        // Assert
        _serviceRecordsRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<ServiceRecordEntity>()), 
            Times.Once);
    }
    
    [Fact]
    public async Task DeleteServiceRecordAsync_ShouldDeleteServiceRecord_WhenServiceRecordExist()
    {
        // Arrange
        var serviceRecordId = Guid.NewGuid();
        
        // Act
        await _serviceRecordsService.DeleteServiceRecordAsync(serviceRecordId);
        
        // Assert
        _serviceRecordsRepositoryMock.Verify(repo => repo.DeleteAsync(It.IsAny<Guid>()), 
            Times.Once);
    }
}