using TerraKeepAPI.DTOs;
using TerraKeepAPI.Types;

namespace TerraKeepAPI.Interfaces;

public interface IDeviceCommandService
{
    Task<IReadOnlyList<DeviceCommandLogDto>> GetCommandLogsAsync(Guid habitatId, Guid userId, CancellationToken ct = default);
    Task<DeviceCommandLogDto> RecordCommandAsync(
        Guid habitatId,
        Guid userId,
        SendDeviceCommandDto dto,
        CommandStatus returnedStatus,
        string? responseMessage = null,
        CancellationToken ct = default);
}
