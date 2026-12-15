using BabyMonitor.API.Common.Behaviors;
using MediatR;

namespace BabyMonitor.API.Features.MonitorSettings.Commands.Update;

public class UpdateMonitorSettingsCommand : IRequest<Unit>, IWriteRequest
{
    public bool? IsAutomaticMode { get; set; }
    public bool? NotificationsEnabled { get; set; }
    public int? ReadingIntervalSeconds { get; set; }
}
