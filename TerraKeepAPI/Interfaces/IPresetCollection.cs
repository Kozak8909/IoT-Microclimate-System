using TerraKeepAPI.Models;

namespace TerraKeepAPI.Interfaces;

public interface IPresetCollection
{
    Task<PresetModel?> GetPresetAsync(Guid id);
    Task<IEnumerable<PresetModel>> GetPresetsAsync(Guid userId);
    Task<PresetModel> CreatePresetAsync(PresetModel preset);
    Task<PresetModel?> UpdatePresetAsync(PresetModel preset);
    Task<bool> DeletePresetAsync(Guid id);
}
