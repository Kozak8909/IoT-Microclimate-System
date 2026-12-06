using TerraKeepAPI.Types;

namespace TerraKeepAPI.Models
{
    public class PresetModel(Guid id, Guid? userId, string name, PresetConditions conditions)
    {
        public Guid Id { get; set; } = id;
        public Guid? UserId { get; set; } = userId;
        public string Name { get; set; } = name;
        public PresetConditions Conditions { get; set; } = conditions;
    }
}
