using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Features.Sensors.Query.List;

public record ListSensorDto(
    int Id, 
    string Name,
    SensorType Type,
    string Unit,
    bool IsEnabled);
