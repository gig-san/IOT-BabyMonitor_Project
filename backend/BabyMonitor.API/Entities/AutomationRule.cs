using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Entities;

public class AutomationRule
{
    public int Id { get; set; }
    public int SensorId { get; set; }
    public Sensor Sensor { get; set; } = null!;
    public int ActuatorId { get; set; }
    public Actuator Actuator { get; set; } = null!;
    public double Threshold { get; set; }
    public ComparisonType ComparisonType { get; set; }
    public bool DesiredState { get; set; }
    public bool IsEnabled { get; set; }
}
