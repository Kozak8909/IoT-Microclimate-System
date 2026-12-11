using System.ComponentModel.DataAnnotations;
using TerraKeepAPI.Models;
using TerraKeepAPI.Types;

namespace TerraKeepAPI.DTOs;

public sealed record DeviceCommandLogDto(
    Guid Id,
    Guid HabitatId,
    Guid? UserId,
    string CommandName,
    string Payload,
    CommandStatus ReturnedStatus,
    string? ResponseMessage,
    DateTimeOffset Timestamp)
{
    public static DeviceCommandLogDto FromModel(DeviceCommandLogModel model) =>
        new(
            model.Id,
            model.HabitatId,
            model.UserId,
            model.CommandName,
            model.Payload,
            model.ReturnedStatus,
            model.ResponseMessage,
            model.Timestamp);
}

public sealed record SendDeviceCommandDto
{
    [Required, MaxLength(80)]
    public required string CommandName { get; init; }

    public string Payload { get; init; } = "{}";
}
