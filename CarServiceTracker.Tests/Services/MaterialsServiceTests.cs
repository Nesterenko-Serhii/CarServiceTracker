using CarServiceTracker.DTO;
using CarServiceTracker.Exceptions;
using CarServiceTracker.Models;
using CarServiceTracker.Repositories;
using CarServiceTracker.Services;
using FluentAssertions;
using Moq;

namespace CarServiceTracker.Tests;

public class MaterialsServiceTests
{
    private readonly Mock<IMaterialsRepository> _materialsRepositoryMock;
    private readonly Mock<IServiceRecordsRepository> _serviceRecordsRepositoryMock;
    private readonly MaterialsService _materialsService;

    public MaterialsServiceTests()
    {
        _materialsRepositoryMock = new Mock<IMaterialsRepository>();
        _serviceRecordsRepositoryMock = new Mock<IServiceRecordsRepository>();
        _materialsService = new MaterialsService(_materialsRepositoryMock.Object, new MapsterMapper.Mapper(), _serviceRecordsRepositoryMock.Object);
    }

    [Fact]
    public async Task GetAllMaterialsAsync_ShouldReturnAllMaterials_WhenMaterialsExist()
    {
        // Arrange
        var materialEntities = new List<MaterialEntity>
        {
            new () {MaterialId = Guid.NewGuid(), Description = "test-description", MaterialName = "test-material-name"},
            new () {MaterialId = Guid.NewGuid(), Description = "test-description-2", MaterialName = "test-material-name-2"}
        };
        _materialsRepositoryMock.Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(materialEntities);
        // Act

        var result = await _materialsService.GetAllMaterialsAsync();
        
        // Assert
        result.Should().BeEquivalentTo(materialEntities);
        _materialsRepositoryMock.Verify(repo => repo.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task AddMaterialsAsync_ShouldAddMaterials_WhenServiceRecordExist()
    {
        // Act
        var serviceRecordId = Guid.NewGuid();

        var materialDto = new MaterialDTO()
        {
            MaterialId = Guid.NewGuid(),
            Description = "test-description",
            MaterialName = "test-material-name",
            Cost = 100
        };

        var materialEntity = new MaterialEntity()
        {
            MaterialId = materialDto.MaterialId,
            Description = materialDto.Description,
            MaterialName = materialDto.MaterialName,
            Cost = materialDto.Cost
        };

        var serviceRecordEntity = new ServiceRecordEntity()
        {
            ServiceRecordId = serviceRecordId,
        };
        
        _serviceRecordsRepositoryMock.Setup(repo => repo.GetByIdAsync(serviceRecordId))
            .ReturnsAsync(serviceRecordEntity);
        _materialsRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<MaterialEntity>()))
            .Returns(Task.CompletedTask);
        
       // Act
       await _materialsService.AddMaterialAsync(serviceRecordId, materialDto);
       
       // Assert
       _materialsRepositoryMock.Verify(repo => repo.AddAsync(It.
           Is<MaterialEntity>(c => c.ServiceRecordId == serviceRecordId)), 
           Times.Once);
       _serviceRecordsRepositoryMock.Verify(repo => repo.GetByIdAsync(serviceRecordId),
           Times.Once);
    }
    [Fact]
    public async Task AddMaterialsAsync_ThrowException_WhenServiceRecordDoesNotExist()
    {
        // Act
        var serviceRecordId = Guid.NewGuid();
        
        var materialDto = new MaterialDTO()
        {
            MaterialId = Guid.NewGuid(),
            Description = "test-description",
            MaterialName = "test-material-name",
            Cost = 100
        };
        
        _serviceRecordsRepositoryMock.Setup(repo => repo.GetByIdAsync(serviceRecordId))
            .ReturnsAsync((ServiceRecordEntity?)null);
        
        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundExeption<ServiceRecordEntity>>(() => _materialsService
            .AddMaterialAsync(serviceRecordId, materialDto));
    } 
    
    [Fact]
    public async Task UpdateMaterialsAsync_ShouldUpdateMaterials_WhenMaterialsExists()
    {
        // Arrange
        var materialDto = new MaterialDTO()
        {
            MaterialId = Guid.NewGuid(),
            Description = "test-description",
            MaterialName = "test-material-name",
            Cost = 100
        };
        
        // Act
        await _materialsService.UpdateMaterialAsync(materialDto);
        
        // Assert
        _materialsRepositoryMock.Verify(repo => repo
                .UpdateAsync(It.IsAny<MaterialEntity>()), 
            Times.Once);
    }
    
    [Fact]
    public async Task DeleteMaterialsAsync_ShouldDeleteMaterials_WhenMaterialsExist()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        
        // Act
        await _materialsService.DeleteMaterialAsync(materialId);
        
        // Assert
        _materialsRepositoryMock.Verify(repo => repo
                .DeleteAsync(It.IsAny<Guid>()), 
            Times.Once);
    }

}