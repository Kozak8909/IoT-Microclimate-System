using TerraKeepAPI.AlertTypes;

namespace TerraKeepAPI.Models;

public class AlertModel(Guid alertId, Guid habitatId, AlertType type, AlertSeverity severity, AlertStatus status, string message, DateTimeOffset createdAt, DateTimeOffset? resolvedAt)
{
    public Guid AlertId { get; set; } = alertId;
    public Guid HabitatId { get; set; } = habitatId;
    public AlertType Type { get; set; } = type;
    public AlertStatus Status { get; set; } = status;
    public AlertSeverity Severity { get; set; } = severity;
    public string Message { get; set; } = message;
    public DateTimeOffset CreatedAt { get; set; } = createdAt;
    public DateTimeOffset? ResolvedAt { get; set; } = resolvedAt;
}