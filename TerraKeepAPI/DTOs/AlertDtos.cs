using System.ComponentModel.DataAnnotations;
using TerraKeepAPI.Models;
using TerraKeepAPI.Types;

namespace TerraKeepAPI.DTOs;

public sealed record AlertDto(
    Guid Id,
    Guid HabitatId,
    AlertType Type,
    AlertSeverity Severity,
    string Message,
    AlertStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ResolvedAt)
{
    public static AlertDto FromModel(AlertModel model) =>
        new(
            model.Id,
            model.HabitatId,
            model.Type,
            model.Severity,
            model.Message,
            model.Status,
            model.CreatedAt,
            model.ResolvedAt);
}

public sealed record UpdateAlertStatusDto
{
    [Required]
    public required AlertStatus Status { get; init; }
}
