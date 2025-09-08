using CarServiceTracker.DTO;
using CarServiceTracker.Models;

namespace CarServiceTracker.Repositories;

public interface IUsersRepository
{
    public Task<UserEntity?> GetUserByIdAsync(Guid id);
    public Task<UserEntity?> GetUserByUsername(string username);
    public Task RegisterUser(UserEntity userEntity);
    public Task UpdateAsync(UserEntity userEntity);
    public Task ChangePasswordAsync(Guid id, string oldPassword, string newPassword);
    public Task DeleteAsync(Guid id);

    public Task SaveDataAsync();
}