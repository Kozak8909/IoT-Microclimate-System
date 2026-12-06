namespace TerraKeepAPI.PresetTypes
{
    public sealed record Conditions
    {
        public TimeOnly DayStart { get; init; }
        public TimeOnly NightStart { get; init; }
        public string TimeZone { get; init; }
        public PhaseTarget DayTarget { get; init; }
        public PhaseTarget NightTarget { get; init; }
        public PhaseTarget GetPhaseTarget(DateTimeOffset now)
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById(TimeZone);
            var localTime = TimeZoneInfo.ConvertTime(now, zone);
            return localTime.TimeOfDay < NightStart && localTime.TimeOfDay > DayStart ? DayTarget : NightTarget;
        }
    }

    public sealed record PhaseTarget
    {
        public double MinTempC { get; init; }
        public double MaxTempC { get; init; }
        public double MinHumidityPct { get; init; }
        public double MaxHumidityPct { get; init; }
        public bool UvLampOn { get; init; }
    }
}