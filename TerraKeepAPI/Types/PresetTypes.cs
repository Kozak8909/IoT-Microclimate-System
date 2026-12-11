namespace TerraKeepAPI.Types
{
    public sealed record PresetConditions
    {
        public TimeOnly DayStart { get; init; }
        public TimeOnly NightStart { get; init; }
        public required string TimeZone { get; init; }
        public required PhaseTarget DayTarget { get; init; }
        public required PhaseTarget NightTarget { get; init; }
        public required SafetyLimits SafetyLimits { get; init; }

        public PhaseTarget GetPhaseTarget(DateTimeOffset now)
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById(TimeZone);
            var localTime = TimeZoneInfo.ConvertTime(now, zone);
            var currentTime = TimeOnly.FromDateTime(localTime.DateTime);
            var isDay = DayStart <= NightStart
                ? currentTime >= DayStart && currentTime < NightStart
                : currentTime >= DayStart || currentTime < NightStart;

            return isDay ? DayTarget : NightTarget;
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

    public sealed record MistingSettings
    {
        public double PulseDurationSecs { get; init; }
        public bool AutoBelowTargetEnabled { get; init; }
        public bool ScheduledEnabled { get; init; }
        public double ScheduledIntervalHours { get; init; }
        public double CooldownMinutes { get; init; }
    }

    public sealed record SafetyLimits
    {
        public double MinTempC { get; init; }
        public double MaxTempC { get; init; }
        public int MaxOverrideDurationSeconds { get; init; }
    }
}
