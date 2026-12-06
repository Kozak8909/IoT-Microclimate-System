using System.ComponentModel.DataAnnotations;
using TerraKeepAPI.Models;
using TerraKeepAPI.Types;

namespace TerraKeepAPI.DTOs;

public sealed record PresetDto(
    Guid Id,
    Guid? UserId,
    string Name,
    PresetConditions Conditions)
{
    public bool IsSystemPreset => UserId is null;

    public static PresetDto FromModel(PresetModel model) =>
        new(model.Id, model.UserId, model.Name, model.Conditions);
}

public sealed record CreatePresetDto
{
    [Required, MaxLength(120)]
    public required string Name { get; init; }

    [Required]
    public required PresetConditions Conditions { get; init; }
}

public sealed record UpdatePresetDto
{
    [MaxLength(120)]
    public string? Name { get; init; }

    public PresetConditions? Conditions { get; init; }
}
