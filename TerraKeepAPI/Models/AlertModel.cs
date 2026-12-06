using TerraKeepAPI.Types;

namespace TerraKeepAPI.Models
{
    public class AlertModel(
        Guid id,
        Guid habitatId,
        AlertType type,
        AlertSeverity severity,
        string message,
        AlertStatus status,
        DateTimeOffset createdAt,
        DateTimeOffset? resolvedAt)
    {
        public Guid Id { get; set; } = id;
        public Guid HabitatId { get; set; } = habitatId;
        public AlertType Type { get; set; } = type;
        public AlertSeverity Severity { get; set; } = severity;
        public string Message { get; set; } = message;
        public AlertStatus Status { get; set; } = status;
        public DateTimeOffset CreatedAt { get; set; } = createdAt;
        public DateTimeOffset? ResolvedAt { get; set; } = resolvedAt;
    }
}
