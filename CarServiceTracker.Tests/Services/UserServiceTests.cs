using CarServiceTracker.DTO;
using CarServiceTracker.Models;
using CarServiceTracker.Repositories;
using CarServiceTracker.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace CarServiceTracker.Tests;

public class UserServiceTests
{
    private readonly Mock<IUsersRepository> _userRepositoryMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _userRepositoryMock = new Mock<IUsersRepository>();
        _jwtServiceMock = new Mock<IJwtService>();
        _userService = new UserService(_userRepositoryMock.Object, new MapsterMapper.Mapper(), _jwtServiceMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_ShouldRegisterUser_WhenDataIsValid()
    {
        // Arrange
        var userDto = new UserDTO
        {
            UserName = "test-user",
            Password = "Test1234!",
            FirstName = "John",
            Email = "john@example.com"
        };
        
        var userEntity = new UserEntity
        {
            Id = Guid.NewGuid(),
            UserName = "test-user",
            Email = "john@example.com"
        };

        _userRepositoryMock.Setup(repo => repo.RegisterUser(It.IsAny<UserEntity>()))
            .Returns(Task.CompletedTask);
        
        _userRepositoryMock.Setup(repo => repo.SaveDataAsync())
            .Returns(Task.CompletedTask);
        
        _jwtServiceMock.Setup(jwt => jwt.GenerateJwtToken(It.IsAny<Guid>(), It.IsAny<string>()))
            .Returns("test-jwt-token");
        
        // Act
        var result = await _userService.RegisterUser(userDto);
        
        // Assert
        result.AccessToken.Should().Be("test-jwt-token");
        _userRepositoryMock.Verify(repo => repo.RegisterUser(It.IsAny<UserEntity>()), Times.Once);
        _userRepositoryMock.Verify(repo => repo.SaveDataAsync(), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnAuthModel_WhenDataIsValid()
    {
        // Arrange
        var loginDto = new LoginDTO
        {
            Username = "test-user",
            Password = "Test1234!",
        };

        var userEntity = new UserEntity
        {
            Id = Guid.NewGuid(),
            UserName = "test-user",
            PasswordHash = new PasswordHasher<UserEntity>().HashPassword(null!, "Test1234!")
        };
        
        _userRepositoryMock.Setup(repo => repo.GetUserByUsername("test-user"))
            .ReturnsAsync(userEntity);
        
        _jwtServiceMock.Setup(jwt => jwt.GenerateJwtToken(It.IsAny<Guid>(), It.IsAny<string>()))
            .Returns("test-jwt-token");
        
        //act
        var result = await _userService.LoginUser(loginDto);
        
        // Assert
        result.AccessToken.Should().Be("test-jwt-token");
        _userRepositoryMock.Verify(repo => repo.GetUserByUsername("test-user"), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateUser_WhenDataIsValid()
    {
        // Arrange
        var userDto = new UserDTO
        {
            Id = Guid.NewGuid(),
            UserName = "updated-user",
            FirstName = "updated-first-name",
            Email = "updated@example.com"
        };
        
        // Act
        await _userService.UpdateAsync(userDto);
        
        // Assert
        _userRepositoryMock.Verify(repo => repo.UpdateAsync(It.IsAny<UserEntity>()), Times.Once);
    }
    
    [Fact]
    public async Task ChangePasswordAsync_ShouldChangePassword_WhenDataIsValid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var oldPassword = "old-password";
        var newPassword = "new-password";

        _userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId))
            .ReturnsAsync(new UserEntity { Id = userId });
        
        // Act
        await _userService.ChangePasswordAsync(userId, oldPassword, newPassword);
        
        // Assert
        _userRepositoryMock.Verify(repo => repo.ChangePasswordAsync(userId, oldPassword, newPassword), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteUser_WhenDataIsValid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        // Act
        await _userService.DeleteAsync(userId);
        
        // Assert
        _userRepositoryMock.Verify(repo => repo.DeleteAsync(It.IsAny<Guid>()), Times.Once);
    }
}