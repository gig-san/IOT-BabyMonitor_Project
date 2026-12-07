using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Entities;

public class DeviceCommand
{
    public int Id { get; set; }
    public int ActuatorId { get; set; }
    public Actuator Actuator { get; set; } = null!;
    public bool DesiredState { get; set; }
    public CommandSource Source { get; set; }
    public CommandStatus Status { get; set; } = CommandStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExecutedAt { get; set; }
}
