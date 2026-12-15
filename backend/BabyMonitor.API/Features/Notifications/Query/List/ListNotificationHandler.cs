using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Common.Pagination;

namespace BabyMonitor.API.Features.Notifications.Query.List;

public class ListNotificationHandler(IAppDbContext db) : IRequestHandler<ListNotificationQuery, PageResult<NotificationDto>>
{
    public async Task<PageResult<NotificationDto>> Handle(ListNotificationQuery request, CancellationToken ct)
    {
        var query = db.Notifications.AsNoTracking();

        if (request.IsRead.HasValue)
            query = query.Where(x => x.IsRead == request.IsRead.Value);

        return await query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
            .Select(x => new NotificationDto(
                x.Id,
                x.SensorReadingId, 
                x.Title, x.Message,
                x.Severity,
                x.IsRead,
                x.CreatedAt))
            .ToPagedResultAsync(request, ct);
    }
}
