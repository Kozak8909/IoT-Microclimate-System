using TerraKeepAPI.DTOs;

namespace TerraKeepAPI.Interfaces;

public interface IPresetService
{
    Task<PresetDto?> GetPresetAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<PresetDto>> GetPresetsAsync(Guid userId, CancellationToken ct = default);
    Task<PresetDto> CreatePresetAsync(Guid userId, CreatePresetDto dto, CancellationToken ct = default);
    Task<PresetDto?> UpdatePresetAsync(Guid id, Guid userId, UpdatePresetDto dto, CancellationToken ct = default);
    Task<bool> DeletePresetAsync(Guid id, Guid userId, CancellationToken ct = default);
}
