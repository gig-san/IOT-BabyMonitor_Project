using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Features.DeviceCommands;

public record DeviceCommandDto(int Id, int ActuatorId, string ActuatorName,
    bool DesiredState, CommandSource Source, CommandStatus Status,
    DateTime CreatedAt, DateTime? ExecutedAt);
