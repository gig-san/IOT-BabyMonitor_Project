using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Features.Notifications.Commands.MarkRead;

public class MarkNotificationReadHandler(IAppDbContext db) : IRequestHandler<MarkNotificationReadCommand, Unit>
{
    public async Task<Unit> Handle(MarkNotificationReadCommand request, CancellationToken ct)
    {
        var notification = await db.Notifications.FindAsync(new object[] { request.Id }, ct)
            ?? throw new NotFoundException("Notifikacija ne postoji.");

        notification.IsRead = true;
        await db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
