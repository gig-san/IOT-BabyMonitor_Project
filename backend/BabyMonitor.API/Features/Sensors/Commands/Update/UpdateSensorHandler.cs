using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Services;

namespace BabyMonitor.API.Features.Sensors.Commands.Update;

public class UpdateSensorHandler(IAppDbContext db, DeviceCommandService commands) : IRequestHandler<UpdateSensorCommand, Unit>
{
    public async Task<Unit> Handle(UpdateSensorCommand request, CancellationToken ct)
    {
        var sensor = await db.Sensors.FindAsync(new object[] { request.Id }, ct)
            ?? throw new NotFoundException("Senzor ne postoji.");
        sensor.IsEnabled = request.IsEnabled!.Value;
        if (!sensor.IsEnabled)
        {
            var actuatorIds = await db.AutomationRules.Where(x => x.SensorId == sensor.Id)
                .Select(x => x.ActuatorId).Distinct().ToListAsync(ct);
            foreach (var actuatorId in actuatorIds)
                await commands.CancelAutomaticAsync(actuatorId, ct);
        }
        await db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
