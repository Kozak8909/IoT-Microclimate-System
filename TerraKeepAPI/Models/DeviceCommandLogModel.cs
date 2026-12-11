using TerraKeepAPI.Types;

namespace TerraKeepAPI.Models
{
    public class DeviceCommandLogModel(
        Guid id,
        Guid habitatId,
        Guid? userId,
        string source,
        string commandName,
        string payload,
        CommandStatus returnedStatus,
        string? responseMessage,
        DateTimeOffset timestamp)
    {
        public Guid Id { get; set; } = id;
        public Guid HabitatId { get; set; } = habitatId;
        public Guid? UserId { get; set; } = userId;
        public string Source { get; set; } = source;
        public string CommandName { get; set; } = commandName;
        public string Payload { get; set; } = payload;
        public CommandStatus ReturnedStatus { get; set; } = returnedStatus;
        public string? ResponseMessage { get; set; } = responseMessage;
        public DateTimeOffset Timestamp { get; set; } = timestamp;
    }
}
