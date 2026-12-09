using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Common.Pagination;

namespace BabyMonitor.API.Features.DeviceCommands.Query.GetHistory;

public class GetHistoryDeviceCommandHandler(IAppDbContext db) : IRequestHandler<GetHistoryDeviceCommandQuery, PageResult<DeviceCommandDto>>
{
    public async Task<PageResult<DeviceCommandDto>> Handle(GetHistoryDeviceCommandQuery request, CancellationToken ct)
    {
        var query = db.DeviceCommands.AsNoTracking();

        if (request.ActuatorId.HasValue)
            query = query.Where(x => x.ActuatorId == request.ActuatorId.Value);

        if (request.Status.HasValue)
            query = query.Where(x => x.Status == request.Status.Value);

        return await query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
            .Select(x => new DeviceCommandDto(
                x.Id, 
                x.ActuatorId,
                x.Actuator.Name,
                x.DesiredState, 
                x.Source,
                x.Status,
                x.CreatedAt, 
                x.ExecutedAt))
            .ToPagedResultAsync(request, ct);
    }
}
