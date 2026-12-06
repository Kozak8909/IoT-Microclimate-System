namespace TerraKeepAPI.Types
{
    public enum ConnectionStatus
    {
        Offline,
        Online
    }

    public sealed record TelemetrySnapshot
    {
        public required DateTimeOffset Timestamp { get; init; }
        public double TemperatureC { get; init; }
        public double HumidityPct { get; init; }
        public double SubstrateMoisturePct { get; init; }
        public double UvIndex { get; init; }
        public double LightLux { get; init; }
        public double WaterLevelPct { get; init; }
        public required ActuatorStates Actuators { get; init; }
    }

    public sealed record ActuatorStates
    {
        public bool HeaterOn { get; init; }
        public bool MisterOn { get; init; }
        public bool UvLampOn { get; init; }
        public bool VentilationOn { get; init; }
    }
}
