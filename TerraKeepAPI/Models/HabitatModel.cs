using TerraKeepAPI.Types;

namespace TerraKeepAPI.Models
{
    public class HabitatModel(
        Guid id,
        Guid userId,
        Guid? activePresetId,
        string name,
        string iotDeviceId,
        ConnectionStatus connectionStatus,
        DateTimeOffset? lastSeenAt,
        TelemetrySnapshot? latestTelemetry)
    {
        private HabitatModel() : this(Guid.Empty, Guid.Empty, null, string.Empty, string.Empty, ConnectionStatus.Offline, null, null) { }

        public Guid Id { get; set; } = id;
        public Guid UserId { get; set; } = userId;
        public Guid? ActivePresetId { get; set; } = activePresetId;
        public string Name { get; set; } = name;
        public string IotDeviceId { get; set; } = iotDeviceId;
        public ConnectionStatus ConnectionStatus { get; set; } = connectionStatus;
        public DateTimeOffset? LastSeenAt { get; set; } = lastSeenAt;
        public TelemetrySnapshot? LatestTelemetry { get; set; } = latestTelemetry;
    }
}
