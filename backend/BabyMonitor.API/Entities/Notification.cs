using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Entities;

public class Notification
{
    public int Id { get; set; }
    public int? SensorReadingId { get; set; }
    public SensorReading? SensorReading { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationSeverity Severity { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
