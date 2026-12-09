using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Features.DeviceCommands.Query.GetPending;

public class GetPendingDeviceCommandHandler(IAppDbContext db) : IRequestHandler<GetPendingDeviceCommandQuery, List<DeviceCommandDto>>
{
    public async Task<List<DeviceCommandDto>> Handle(GetPendingDeviceCommandQuery request, CancellationToken ct)
    {
        return await db.DeviceCommands.AsNoTracking()
            .Where(x => x.Status == CommandStatus.Pending && x.Actuator.IsEnabled)
            .OrderBy(x => x.CreatedAt).ThenBy(x => x.Id)
            .Take(100)
            .Select(x => new DeviceCommandDto(
                x.Id,
                x.ActuatorId,
                x.Actuator.Name,
                x.DesiredState,
                x.Source,
                x.Status,
                x.CreatedAt,
                x.ExecutedAt))
            .ToListAsync(ct);
    }
}
