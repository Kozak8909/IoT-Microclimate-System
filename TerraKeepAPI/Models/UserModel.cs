namespace TerraKeepAPI.Models
{
    public class UserModel(Guid id, string email, string? phone, string passwordHash, string? organization, DateTimeOffset createdAt)
    {
        public Guid Id { get; set; } = id;
        public string Email { get; set; } = email;
        public string? Phone { get; set; } = phone;
        public string PasswordHash { get; set; } = passwordHash;
        public string? Organization { get; set; } = organization;
        public DateTimeOffset CreatedAt { get; set; } = createdAt;
    }
}
