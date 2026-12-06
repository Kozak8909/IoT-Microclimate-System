using TerraKeepAPI.PresetTypes;

namespace TerraKeepAPI.Models
{
    public class PresetModel(Guid id, Guid userId, string name, Conditions targetConditions, DateTimeOffset createdAt)
    {
        public Guid Id { get; set; } = id;
        public Guid UserId { get; set; } = userId;
        public string Name { get; set; } = name;
        public Conditions TargetConditions { get; set; } = targetConditions;
        public DateTimeOffset CreatedAt { get; set; } = createdAt;
    }
}