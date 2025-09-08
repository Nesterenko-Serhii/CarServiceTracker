using CarServiceTracker.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarServiceTracker.Repositories;

public class UsersRepository(CarServiceTrackerDbContext dbContext, UserManager<UserEntity> userManager)
    : IUsersRepository
{
    
    public async Task<UserEntity?> GetUserByIdAsync(Guid id)
    {
        return await dbContext.Users.FindAsync(id);
    }

    public async Task<UserEntity?> GetUserByUsername(string username)
    {
        return await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == username);
    }

    public async Task RegisterUser(UserEntity userEntity)
    {
        await userManager.CreateAsync(userEntity, userEntity.PasswordHash!);
    }
    
    public async Task UpdateAsync(UserEntity userEntity)
    {
        await dbContext.Users
            .Where(u => u.Id == userEntity.Id)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(u => u.FirstName, userEntity.FirstName)
                    .SetProperty(u => u.LastName, userEntity.LastName)
                    .SetProperty(u => u.PhoneNumber, userEntity.PhoneNumber)
                    .SetProperty(u => u.Username, userEntity.Username)
                    .SetProperty(u => u.Email, userEntity.Email));
    }

    public async Task ChangePasswordAsync(Guid id, string oldPassword, string newPassword)
    {
        var userEntity = await userManager.FindByIdAsync(id.ToString());
        if (userEntity != null) 
            await userManager.ChangePasswordAsync(userEntity, oldPassword, newPassword);
    }
    
    public async Task DeleteAsync(Guid id)
    {
        await dbContext.Users
            .Where(u => u.Id == id)
            .ExecuteDeleteAsync();
    }
    
    public async Task SaveDataAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}