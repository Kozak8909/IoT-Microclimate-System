using TerraKeepAPI.Types;

namespace TerraKeepAPI.Models
{
    public class PresetModel(Guid id, Guid? userId, string name, PresetConditions conditions)
    {
        private PresetModel() : this(Guid.Empty, null, string.Empty, null!) { }

        public Guid Id { get; set; } = id;
        public Guid? UserId { get; set; } = userId;
        public string Name { get; set; } = name;
        public PresetConditions Conditions { get; set; } = conditions;
    }
}
