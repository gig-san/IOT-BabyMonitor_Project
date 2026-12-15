using BabyMonitor.API.Enums;
namespace BabyMonitor.API.Features.Notifications;

public record NotificationDto(
    int Id,
    int? SensorReadingId, 
    string Title,
    string Message, 
    NotificationSeverity Severity,
    bool IsRead, 
    DateTime CreatedAt);
