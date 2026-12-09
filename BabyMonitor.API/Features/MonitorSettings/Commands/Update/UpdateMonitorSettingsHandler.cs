using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Services;

namespace BabyMonitor.API.Features.MonitorSettings.Commands.Update;

public class UpdateMonitorSettingsHandler(IAppDbContext db, DeviceCommandService commands) : IRequestHandler<UpdateMonitorSettingsCommand, Unit>
{
    public async Task<Unit> Handle(UpdateMonitorSettingsCommand request, CancellationToken ct)
    {
        var settings = await db.MonitorSettings.FindAsync(new object[] { 1 }, ct)
            ?? throw new NotFoundException("Postavke nisu inicijalizovane.");

        settings.IsAutomaticMode = request.IsAutomaticMode!.Value;
        settings.NotificationsEnabled = request.NotificationsEnabled!.Value;
        settings.ReadingIntervalSeconds = request.ReadingIntervalSeconds!.Value;

        if (!settings.IsAutomaticMode)
            await commands.CancelAutomaticAsync(null, ct);

        await db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
