using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Services;

namespace BabyMonitor.API.Features.AutomationRules.Commands.Delete;

public class DeleteAutomationRuleHandler(IAppDbContext db, DeviceCommandService commands) : IRequestHandler<DeleteAutomationRuleCommand, Unit>
{
    public async Task<Unit> Handle(DeleteAutomationRuleCommand request, CancellationToken ct)
    {
        var rule = await db.AutomationRules.FindAsync(new object[] { request.Id }, ct)
            ?? throw new NotFoundException("Pravilo ne postoji.");

        await commands.CancelAutomaticAsync(rule.ActuatorId, ct);

        db.AutomationRules.Remove(rule);

        await db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
