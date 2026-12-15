using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Entities;

public class SensorReading
{
    public int Id { get; set; }
    public int SensorId { get; set; }
    public Sensor Sensor { get; set; } = null!;
    public double Value { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
