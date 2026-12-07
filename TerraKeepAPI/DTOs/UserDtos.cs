using System.ComponentModel.DataAnnotations;
using TerraKeepAPI.Models;

namespace TerraKeepAPI.DTOs;

public sealed record UserDto(
    Guid Id,
    string Username,
    string? Organization,
    DateTimeOffset CreatedAt)
{
    public static UserDto FromModel(UserModel model) =>
        new(model.Id, model.Username, model.Organization, model.CreatedAt);
}

public sealed record CreateUserDto
{
    [Required, MaxLength(100)]
    public required string Username { get; init; }

    [Required, EmailAddress]
    public required string Email { get; init; }

    [Required, Phone]
    public required string PhoneNumber { get; init; }

    [Required, MinLength(8)]
    public required string Password { get; init; }

    [MaxLength(150)]
    public string? Organization { get; init; }
}

public sealed record LoginUserDto
{
    [Required]
    public required string Username { get; init; }

    [Required]
    public required string Password { get; init; }
}

public sealed record UpdateUserDto
{
    [MaxLength(100)]
    public string? Username { get; init; }

    [MinLength(8)]
    public string? Password { get; init; }

    [MaxLength(150)]
    public string? Organization { get; init; }
}
