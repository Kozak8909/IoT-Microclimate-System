namespace TerraKeepAPI.Models;

public class RefreshModel(Guid userId, string hashedRefreshToken, DateTimeOffset expiresAt, DateTimeOffset? revokedAt)
{
    public string HashedRefreshToken { get; set; } = hashedRefreshToken;
    public Guid UserId { get; set; } = userId;
    public DateTimeOffset ExpiresAt { get; set; } = expiresAt;
    public DateTimeOffset? RevokedAt { get; set; } = revokedAt;
}