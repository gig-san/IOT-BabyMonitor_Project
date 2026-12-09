using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Features.Notifications.Query.GetUnreadCount;

public class GetUnreadNotificationCountHandler(IAppDbContext db) : IRequestHandler<GetUnreadNotificationCountQuery, int>
{
    public async Task<int> Handle(GetUnreadNotificationCountQuery request, CancellationToken ct)
    {
        return await db.Notifications.CountAsync(x => !x.IsRead, ct);
    }
}
