using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Features.DeviceCommands.Commands.Cancel;

public class CancelDeviceCommandHandler(IAppDbContext db) : IRequestHandler<CancelDeviceCommandRequest, Unit>
{
    public async Task<Unit> Handle(CancelDeviceCommandRequest request, CancellationToken ct)
    {
        var command = await db.DeviceCommands.FindAsync(new object[] { request.Id }, ct)
            ?? throw new NotFoundException("Komanda ne postoji.");

        if (command.Status == CommandStatus.Cancelled)
            return Unit.Value;

        if (command.Status != CommandStatus.Pending)
            throw new ConflictException("Samo komande na čekanju mogu se otkazati.");

        command.Status = CommandStatus.Cancelled;
        await db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
