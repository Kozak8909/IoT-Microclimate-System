using TerraKeepAPI.DTOs;
using TerraKeepAPI.Types;

namespace TerraKeepAPI.Interfaces;

public interface IAlertService
{
    Task<IReadOnlyList<AlertDto>> GetAlertsByHabitatAsync(Guid habitatId, Guid userId, AlertStatus? status = null, CancellationToken ct = default);
    Task<AlertDto> RaiseAlertAsync(Guid habitatId, AlertType type, AlertSeverity severity, string message, CancellationToken ct = default);
    Task<AlertDto?> UpdateAlertStatusAsync(Guid alertId, Guid userId, AlertStatus status, CancellationToken ct = default);
}
