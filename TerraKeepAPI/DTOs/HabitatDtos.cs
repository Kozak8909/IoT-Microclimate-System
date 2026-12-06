using System.ComponentModel.DataAnnotations;
using TerraKeepAPI.Models;
using TerraKeepAPI.Types;

namespace TerraKeepAPI.DTOs;

public sealed record HabitatDto(
    Guid Id,
    Guid UserId,
    Guid? ActivePresetId,
    string Name,
    string IotDeviceId,
    ConnectionStatus ConnectionStatus,
    DateTimeOffset? LastSeenAt,
    TelemetrySnapshot? LatestTelemetry)
{
    public static HabitatDto FromModel(HabitatModel model) =>
        new(
            model.Id,
            model.UserId,
            model.ActivePresetId,
            model.Name,
            model.IotDeviceId,
            model.ConnectionStatus,
            model.LastSeenAt,
            model.LatestTelemetry);
}

public sealed record CreateHabitatDto
{
    [Required, MaxLength(120)]
    public required string Name { get; init; }

    [Required, MaxLength(128)]
    public required string IotDeviceId { get; init; }

    public Guid? ActivePresetId { get; init; }
}

public sealed record UpdateHabitatDto
{
    [MaxLength(120)]
    public string? Name { get; init; }

    [MaxLength(128)]
    public string? IotDeviceId { get; init; }

    public Guid? ActivePresetId { get; init; }
}

public sealed record AssignPresetDto
{
    public Guid? PresetId { get; init; }
}
