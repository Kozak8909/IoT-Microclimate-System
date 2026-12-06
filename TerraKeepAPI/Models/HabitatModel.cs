using TerraKeepAPI.HabitatTypes;

namespace TerraKeepAPI.Models
{
    public class HabitatModel(Guid id, Guid userId, Guid? activePreset, string name, string ioTDeviceId, DateTimeOffset lastSeenAt, ConnectionStatus status, TelemetrySnapshot? latestTelemetry, DateTimeOffset createdAt)
    {
        public Guid Id { get; set; } = id;
        public Guid UserId { get; set; } = userId;
        public Guid? ActivePreset { get; set; } = activePreset;
        public string Name { get; set; } = name;
        public string IoTDeviceId { get; set; } = ioTDeviceId;
        public DateTimeOffset LastSeenAt { get; set; } = lastSeenAt;
        public ConnectionStatus Status { get; set; } = status;
        public TelemetrySnapshot? LatestTelemetry { get; set; } = latestTelemetry;
        public DateTimeOffset CreatedAt { get; set; } = createdAt;
    }
}