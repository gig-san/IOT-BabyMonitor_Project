using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Features.Actuators.Commands.Update;

public class UpdateActuatorHandler(IAppDbContext db)
    : IRequestHandler<UpdateActuatorCommand, Unit>
{
    public async Task<Unit> Handle(
        UpdateActuatorCommand request,
        CancellationToken cancellationToken)
    {
        var actuator = await db.Actuators
            .FirstOrDefaultAsync(
                x => x.Id == request.Id,
                cancellationToken);

        if (actuator == null)
            throw new NotFoundException("Aktuator ne postoji.");

        if (request.IsEnabled == false && await db.DeviceCommands.AnyAsync(
    x => x.ActuatorId == actuator.Id &&
         x.Status == CommandStatus.Pending,
    cancellationToken))
        {
            throw new ConflictException(
                "Prvo potvrdi ili otkaži komandu na čekanju.");
        }

        actuator.Name = request.Name.Trim();
        actuator.IsEnabled = request.IsEnabled!.Value;

        await db.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}