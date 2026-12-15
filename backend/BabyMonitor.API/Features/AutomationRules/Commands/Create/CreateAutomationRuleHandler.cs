using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Entities;
using BabyMonitor.API.Services;

namespace BabyMonitor.API.Features.AutomationRules.Commands.Create;

public class CreateAutomationRuleHandler(IAppDbContext db, DeviceCommandService commands) : IRequestHandler<CreateAutomationRuleCommand, int>
{
    public async Task<int> Handle(CreateAutomationRuleCommand request, CancellationToken ct)
    {
        if (!await db.Sensors.AnyAsync(x => x.Id == request.SensorId, ct))
            throw new NotFoundException("Senzor ne postoji.");

        if (!await db.Actuators.AnyAsync(x => x.Id == request.ActuatorId, ct))
            throw new NotFoundException("Aktuator ne postoji.");

        var rule = new AutomationRule
        {
            SensorId = request.SensorId, 
            ActuatorId = request.ActuatorId,
            Threshold = request.Threshold!.Value, 
            ComparisonType = request.ComparisonType!.Value,
            DesiredState = request.DesiredState!.Value, 
            IsEnabled = request.IsEnabled!.Value
        };
        db.AutomationRules.Add(rule);
        if (rule.IsEnabled)
            await commands.CancelAutomaticAsync(rule.ActuatorId, ct);

        await db.SaveChangesAsync(ct);
        return rule.Id;
    }
}
