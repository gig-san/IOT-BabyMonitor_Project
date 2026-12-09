using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Services;

namespace BabyMonitor.API.Features.AutomationRules.Commands.Update;

public class UpdateAutomationRuleHandler(IAppDbContext db, DeviceCommandService commands) : IRequestHandler<UpdateAutomationRuleCommand, Unit>
{
    public async Task<Unit> Handle(UpdateAutomationRuleCommand request, CancellationToken ct)
    {
        var rule = await db.AutomationRules.FindAsync(new object[] { request.Id }, ct)
            ?? throw new NotFoundException("Pravilo ne postoji.");

        if (!await db.Sensors.AnyAsync(x => x.Id == request.SensorId, ct))
            throw new NotFoundException("Senzor ne postoji.");

        if (!await db.Actuators.AnyAsync(x => x.Id == request.ActuatorId, ct))
            throw new NotFoundException("Aktuator ne postoji.");

        await commands.CancelAutomaticAsync(rule.ActuatorId, ct);

        if (request.ActuatorId != rule.ActuatorId)
            await commands.CancelAutomaticAsync(request.ActuatorId, ct);

        rule.SensorId = request.SensorId;
        rule.ActuatorId = request.ActuatorId;
        rule.Threshold = request.Threshold!.Value;
        rule.ComparisonType = request.ComparisonType!.Value;
        rule.DesiredState = request.DesiredState!.Value;
        rule.IsEnabled = request.IsEnabled!.Value;

        await db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
