using CarServiceTracker.DTO;
using CarServiceTracker.Exceptions;
using CarServiceTracker.Models;
using CarServiceTracker.Repositories;
using CarServiceTracker.Services;
using FluentAssertions;
using Moq;

namespace CarServiceTracker.Tests;

public class RepairWorkTypesServiceTests
{
    private readonly Mock<IRepairWorkTypesRepository> _repairWorkTypesRepositoryMock;
    private readonly Mock<IServiceRecordsRepository> _serviceRecordsRepositoryMock;
    private readonly RepairWorkTypesService _repairWorkTypesService;

    public RepairWorkTypesServiceTests()
    {
        _repairWorkTypesRepositoryMock = new Mock<IRepairWorkTypesRepository>(); 
        _serviceRecordsRepositoryMock = new Mock<IServiceRecordsRepository>();
        _repairWorkTypesService = new RepairWorkTypesService(_repairWorkTypesRepositoryMock.Object, new MapsterMapper.Mapper(), _serviceRecordsRepositoryMock.Object);
    }

    [Fact]
    public async Task GetAllRepairWorkTypesAsync_ShouldReturnAllRepairWorkTypes_WhenRepairWorkTypesExist()
    {
        // Arrange
        var repairWorkTypeEntities = new List<RepairWorkTypeEntity>
        {
            new () {RepairWorkTypeId = Guid.NewGuid(), Description = "test-description", TaskName = "test-task-name"},
            new () {RepairWorkTypeId = Guid.NewGuid(), Description = "test-description-2", TaskName = "test-task-name-2"},
        };
        _repairWorkTypesRepositoryMock.Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(repairWorkTypeEntities);
        // Act

        var result = await _repairWorkTypesService.GetAllRepairWorkTypesAsync();
        
        // Assert
        result.Should().BeEquivalentTo(repairWorkTypeEntities);
        _repairWorkTypesRepositoryMock.Verify(repo => repo.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task AddRepairWorkTypesAsync_ShouldAddRepairWorkTypes_WhenServiceRecordExist()
    {
        // Act
        var serviceRecordId = Guid.NewGuid();

        var repairWorkTypeDto = new RepairWorkTypeDTO()
        {
            RepairWorkTypeId = Guid.NewGuid(),
            Description = "test-description",
            TaskName = "test-task-name",
            Cost = 100
        };

        var repairWorkTypeEntity = new RepairWorkTypeEntity()
        {
            RepairWorkTypeId = repairWorkTypeDto.RepairWorkTypeId,
            Description = repairWorkTypeDto.Description,
            TaskName = repairWorkTypeDto.TaskName,
            Cost = repairWorkTypeDto.Cost
        };

        var serviceRecordEntity = new ServiceRecordEntity()
        {
            ServiceRecordId = serviceRecordId,
        };
        
        _serviceRecordsRepositoryMock.Setup(repo => repo.GetByIdAsync(serviceRecordId))
            .ReturnsAsync(serviceRecordEntity);
        _repairWorkTypesRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<RepairWorkTypeEntity>()))
            .Returns(Task.CompletedTask);
        
       // Act
       await _repairWorkTypesService.AddRepairWorkTypeAsync(serviceRecordId, repairWorkTypeDto);
       
       // Assert
       _repairWorkTypesRepositoryMock.Verify(repo => repo.AddAsync(It.
           Is<RepairWorkTypeEntity>(c => c.ServiceRecordId == serviceRecordId)), 
           Times.Once);
       _serviceRecordsRepositoryMock.Verify(repo => repo.GetByIdAsync(serviceRecordId),
           Times.Once);
    }
    [Fact]
    public async Task AddRepairWorkTypesAsync_ThrowException_WhenServiceRecordDoesNotExist()
    {
        // Act
        var serviceRecordId = Guid.NewGuid();
        
        var repairWorkTypeDto = new RepairWorkTypeDTO()
        {
            RepairWorkTypeId = Guid.NewGuid(),
            Description = "test-description",
            TaskName = "test-task-name",
            Cost = 100
        };
        
        _serviceRecordsRepositoryMock.Setup(repo => repo.GetByIdAsync(serviceRecordId))
            .ReturnsAsync((ServiceRecordEntity?)null);
        
        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundExeption<ServiceRecordEntity>>(() => _repairWorkTypesService
            .AddRepairWorkTypeAsync(serviceRecordId, repairWorkTypeDto));
    } 
    
    [Fact]
    public async Task UpdateRepairWorkTypesAsync_ShouldUpdateRepairWorkTypes_WhenRepairWorkTypesExists()
    {
        // Arrange
        var repairWorkTypeDto = new RepairWorkTypeDTO()
        {
            RepairWorkTypeId = Guid.NewGuid(),
            Description = "test-description",
            TaskName = "test-task-name",
            Cost = 100
        };
        
        // Act
        await _repairWorkTypesService.UpdateRepairWorkTypeAsync(repairWorkTypeDto);
        
        // Assert
        _repairWorkTypesRepositoryMock.Verify(repo => repo
                .UpdateAsync(It.IsAny<RepairWorkTypeEntity>()), 
            Times.Once);
    }
    
    [Fact]
    public async Task DeleteRepairWorkTypesAsync_ShouldDeleteRepairWorkTypes_WhenRepairWorkTypesExist()
    {
        // Arrange
        var repairWorkTypeId = Guid.NewGuid();
        
        // Act
        await _repairWorkTypesService.DeleteRepairWorkTypeAsync(repairWorkTypeId);
        
        // Assert
        _repairWorkTypesRepositoryMock.Verify(repo => repo
                .DeleteAsync(It.IsAny<Guid>()), 
            Times.Once);
    }
}