using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Entities;

public class Actuator
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ActuatorType Type { get; set; }
    public bool IsEnabled { get; set; }
    // null znači da ESP32 još nije potvrdio stanje.
    public bool? IsOn { get; set; }
    public DateTime? LastUpdatedAt { get; set; }
    public ICollection<DeviceCommand> Commands { get; set; } = new List<DeviceCommand>();
    public ICollection<AutomationRule> Rules { get; set; } = new List<AutomationRule>();
}
