using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Entities;

public class MonitorSettings
{
    public int Id { get; set; }
    public bool IsAutomaticMode { get; set; }
    public bool NotificationsEnabled { get; set; } = true;
    public int ReadingIntervalSeconds { get; set; } = 5;
}
