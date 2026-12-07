using TerraKeepAPI.DTOs;

namespace TerraKeepAPI.Interfaces;

public interface IUserService
{
    Task<UserDto?> VerifyCredentialsAsync(string username, string password, CancellationToken ct = default);
    Task<UserDto> CreateUserAsync(CreateUserDto dto, CancellationToken ct = default);
    Task<UserDto?> UpdateUserAsync(Guid id, UpdateUserDto dto, CancellationToken ct = default);
    Task<bool> DeleteUserAsync(Guid id, CancellationToken ct = default);
}
