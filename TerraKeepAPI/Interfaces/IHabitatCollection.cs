using TerraKeepAPI.Models;
using TerraKeepAPI.Types;

namespace TerraKeepAPI.Interfaces;

public interface IHabitatCollection
{
    Task<HabitatModel?> GetHabitatAsync(Guid id);
    Task<HabitatModel?> GetHabitatByDeviceIdAsync(string iotDeviceId);
    Task<IEnumerable<HabitatModel>> GetHabitatsAsync(Guid userId);
    Task<HabitatModel> CreateHabitatAsync(HabitatModel habitat);
    Task<HabitatModel?> UpdateHabitatAsync(HabitatModel habitat);
    Task<bool> UpdateTelemetryAsync(Guid id, TelemetrySnapshot telemetry, DateTimeOffset lastSeenAt);
    Task<bool> UpdateConnectionStatusAsync(Guid id, ConnectionStatus status);
    Task<bool> DeleteHabitatAsync(Guid id);
}
