using System.Security.Authentication;
using CarServiceTracker.DTO;
using CarServiceTracker.Exceptions;
using CarServiceTracker.Models;
using CarServiceTracker.Repositories;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;

namespace CarServiceTracker.Services;

public class UserService(IUsersRepository usersRepository, IMapper mapper,
    IJwtService jwtService) : IUserService
{
    public async Task<UserEntity?> GetUserByIdAsync(Guid id)
    {
        return await usersRepository.GetUserByIdAsync(id);
    }
    
    public async Task<AuthModel> RegisterUser(UserDTO model)
    {
        var userEntity = mapper.Map<UserEntity>(model);
        var passwordHash = new PasswordHasher<UserEntity>().HashPassword(userEntity, model.Password);
        userEntity.PasswordHash = passwordHash;
        await usersRepository.RegisterUser(userEntity);
        await usersRepository.SaveDataAsync();
        return new AuthModel
        {
           AccessToken = jwtService.GenerateJwtToken(userEntity.Id, userEntity.UserName)
        };
    }

    public async Task<AuthModel> LoginUser(LoginDTO model)
    {
        var userEntity = mapper.Map<UserEntity>(model);
        var user = await usersRepository.GetUserByUsername(userEntity.Username);
        
        if (user == null)
        {
            throw new SignInFailedException("User not found");
        }
        
        var result = new PasswordHasher<UserEntity>()
            .VerifyHashedPassword(user!, user.PasswordHash, model.Password);
        if (result != PasswordVerificationResult.Success)
        {
            throw new InvalidCredentialsExeption("Invalid username or password");
        }
        
             var token = jwtService.GenerateJwtToken(user.Id, user.Username);
             return new AuthModel
             {
                 AccessToken = token
             };
    }
    
    public async Task UpdateAsync(UserDTO model)
    {
        var userEntity = mapper.Map<UserEntity>(model);
        await usersRepository.UpdateAsync(userEntity);
    }

    public async Task ChangePasswordAsync(Guid id, string oldPassword, string newPassword)
    {
        var userEntity = await usersRepository.GetUserByIdAsync(id);
        if (userEntity != null) 
            await usersRepository.ChangePasswordAsync(userEntity.Id, oldPassword, newPassword);
    }
    
    public async Task DeleteAsync(Guid id)
    {
        await usersRepository.DeleteAsync(id);
    }
}