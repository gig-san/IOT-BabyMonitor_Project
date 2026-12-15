using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Features.DeviceCommands.Commands.Confirm;

public class ConfirmDeviceCommandHandler(IAppDbContext db) : IRequestHandler<ConfirmDeviceCommandRequest, Unit>
{
    public async Task<Unit> Handle(ConfirmDeviceCommandRequest request, CancellationToken ct)
    {
        var command = await db.DeviceCommands.Include(x => x.Actuator)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new NotFoundException("Komanda ne postoji.");

        var status = request.Succeeded == true ? CommandStatus.Executed : CommandStatus.Failed;

        if (request.Succeeded == true && request.ActualState != command.DesiredState)
            throw new BadRequestException("Potvrđeno stanje ne odgovara zahtijevanom stanju.");

        if (command.Status != CommandStatus.Pending)
        {
  
            if (command.Status == status)
                return Unit.Value;
            throw new ConflictException("Komanda više nije na čekanju.");
        }

        command.Status = status;
        command.ExecutedAt = DateTime.UtcNow;
        command.Actuator.IsOn = request.ActualState;
        command.Actuator.LastUpdatedAt = command.ExecutedAt;
        await db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
