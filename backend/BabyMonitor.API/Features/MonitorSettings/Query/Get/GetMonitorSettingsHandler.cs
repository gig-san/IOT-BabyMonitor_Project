using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Features.MonitorSettings.Query.Get;

public class GetMonitorSettingsHandler(IAppDbContext db) : IRequestHandler<GetMonitorSettingsQuery, GetMonitorSettingsDto>
{
    public async Task<GetMonitorSettingsDto> Handle(GetMonitorSettingsQuery request, CancellationToken ct)
    {
        var settings = await db.MonitorSettings.AsNoTracking().
            SingleOrDefaultAsync(x => x.Id == 1, ct)
            ?? throw new NotFoundException("Postavke nisu inicijalizovane.");

        return new GetMonitorSettingsDto(settings.Id,
            settings.IsAutomaticMode,
            settings.NotificationsEnabled, 
            settings.ReadingIntervalSeconds);
    }
}
