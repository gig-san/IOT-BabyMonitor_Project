namespace BabyMonitor.API.Features.MonitorSettings.Query.Get;

public record GetMonitorSettingsDto(int Id,
    bool IsAutomaticMode,
    bool NotificationsEnabled,
    int ReadingIntervalSeconds);
