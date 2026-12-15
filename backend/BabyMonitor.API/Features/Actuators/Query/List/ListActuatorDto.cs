using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Features.Actuators.Queries.List;

public record ListActuatorDto(
    int Id,
    string Name,
    ActuatorType Type,
    bool IsEnabled,
    bool? IsOn,
    DateTime? LastUpdatedAt
);
