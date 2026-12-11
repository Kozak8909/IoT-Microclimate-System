namespace TerraKeepAPI.Types
{
    public enum ConnectionStatus
    {
        Offline,
        Online
    }

    public sealed record TelemetrySnapshot
    {
        public double TempC { get; init; }
        public double HumidityPct { get; init; }
        public double UvbIndex { get; init; }
        public double SubstrateMoisturePct { get; init; }
        public double WaterLevelPct { get; init; }
        public required DateTimeOffset RecordedAt { get; init; }
        public required ActuatorStates Actuators { get; init; }
    }

    public sealed record ActuatorStates
    {
        public required ActuatorState MistNozzle { get; init; }
        public required ActuatorState UvbLamp { get; init; }
        public required ActuatorState ExhaustFan { get; init; }
    }

    public sealed record ActuatorState
    {
        public bool IsOn { get; init; }
        public bool IsManualOverride { get; init; }
    }
}
