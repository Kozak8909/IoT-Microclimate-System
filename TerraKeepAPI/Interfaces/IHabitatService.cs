using TerraKeepAPI.DTOs;
using TerraKeepAPI.Types;

namespace TerraKeepAPI.Interfaces;

public interface IHabitatService
{
    Task<HabitatDto?> GetHabitatAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<HabitatDto?> GetHabitatByDeviceIdAsync(string iotDeviceId, CancellationToken ct = default);
    Task<IReadOnlyList<HabitatDto>> GetHabitatsAsync(Guid userId, CancellationToken ct = default);
    Task<HabitatDto> CreateHabitatAsync(Guid userId, CreateHabitatDto dto, CancellationToken ct = default);
    Task<HabitatDto?> UpdateHabitatAsync(Guid id, Guid userId, UpdateHabitatDto dto, CancellationToken ct = default);
    Task<HabitatDto?> AssignPresetAsync(Guid id, Guid userId, Guid? presetId, CancellationToken ct = default);
    Task<bool> UpdateTelemetryAsync(string iotDeviceId, TelemetrySnapshot telemetry, DateTimeOffset lastSeenAt, CancellationToken ct = default);
    Task<bool> UpdateConnectionStatusAsync(string iotDeviceId, ConnectionStatus status, CancellationToken ct = default);
    Task<bool> DeleteHabitatAsync(Guid id, Guid userId, CancellationToken ct = default);
}
