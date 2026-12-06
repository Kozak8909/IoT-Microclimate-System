namespace TerraKeepAPI.Models
{
    public class UserModel(Guid id, string username, string passwordHash, string? organization, DateTimeOffset createdAt)
    {
        public Guid Id { get; set; } = id;
        public string Username { get; set; } = username;
        public string PasswordHash { get; set; } = passwordHash;
        public string? Organization { get; set; } = organization;
        public DateTimeOffset CreatedAt { get; set; } = createdAt;
    }
}
