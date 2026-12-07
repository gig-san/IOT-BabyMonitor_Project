using BabyMonitor.API.Enums;

namespace BabyMonitor.API.DTOs;

public record SensorDto(int Id, string Name, SensorType Type, string Unit, bool IsEnabled);
