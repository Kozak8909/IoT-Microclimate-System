namespace TerraKeepAPI.Types
{
    public enum AlertType
    {
        TempOutOfRange,
        HumidityOutOfRange,
        LowWater,
        DeviceOffline,
        HardwareFault
    }

    public enum AlertSeverity
    {
        Warning,
        Critical
    }

    public enum AlertStatus
    {
        Active,
        Acknowledged,
        Resolved
    }
}
