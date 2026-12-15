using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Enums;
using BabyMonitor.API.Services;

namespace BabyMonitor.API.Features.DeviceCommands.Commands.Create;

public class CreateDeviceCommandHandler(IAppDbContext db, DeviceCommandService commands) : IRequestHandler<CreateDeviceCommandRequest, int>
{
    public async Task<int> Handle(CreateDeviceCommandRequest request, CancellationToken ct)
    {
        var actuator = await db.Actuators.FindAsync(new object[] { request.ActuatorId }, ct)
            ?? throw new NotFoundException("Aktuator ne postoji.");

        if (!actuator.IsEnabled)
            throw new BadRequestException("Aktuator nije dostupan.");

        var pending = await commands.FindPendingAsync(actuator.Id, ct);

        if (pending != null)
        {
            if (pending.Source == CommandSource.Manual)
            {
                if (pending.Source == CommandSource.Manual &&
                    pending.DesiredState == request.DesiredState!.Value)
                {
                    return pending.Id;
                }

            }

            pending.Status = CommandStatus.Cancelled;
        }

        var command = commands.Queue(actuator.Id, request.DesiredState!.Value, CommandSource.Manual);
        await db.SaveChangesAsync(ct);
        return command.Id;
    }
}
