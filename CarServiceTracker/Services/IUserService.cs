using CarServiceTracker.DTO;
using CarServiceTracker.Models;

namespace CarServiceTracker.Services;

public interface IUserService
{
    public Task<UserEntity?> GetUserByIdAsync(Guid id);
    public Task<AuthModel> RegisterUser(UserDTO model);
    public Task<AuthModel> LoginUser(LoginDTO model);
    public Task UpdateAsync(UserDTO model);
    public Task ChangePasswordAsync(Guid id, string oldPassword, string newPassword);
    public Task DeleteAsync(Guid id);
}