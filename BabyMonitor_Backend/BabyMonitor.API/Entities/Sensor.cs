using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Entities;

public class Sensor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public SensorType Type { get; set; }
    public string Unit { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public ICollection<SensorReading> Readings { get; set; } = new List<SensorReading>();
    public ICollection<AutomationRule> Rules { get; set; } = new List<AutomationRule>();
}
