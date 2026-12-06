using TerraKeepAPI.Models;

namespace TerraKeepAPI.Interfaces;

public interface IUserCollection
{
    Task<UserModel?> GetUserAsync(Guid id);
    Task<UserModel?> GetUserByUsernameAsync(string username);
    Task<UserModel> CreateUserAsync(UserModel user);
    Task<UserModel?> UpdateUserAsync(UserModel user);
    Task<bool> DeleteUserAsync(Guid id);
}
