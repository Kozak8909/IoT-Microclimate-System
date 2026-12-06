namespace TerraKeepAPI.HabitatTypes
{
    public enum ConnectionStatus
    {
        Offline,
        Online
    }
    public sealed record TelemetrySnapshot(DateTimeOffset timestamp)
    {
        public DateTimeOffset Timestamp { get; set; } = timestamp;
    }
}