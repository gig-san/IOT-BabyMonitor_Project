using BabyMonitor.API.Common.Exceptions;
using BabyMonitor.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Features.Actuators.Commands.ReportStates;

public sealed class ReportActuatorStatesHandler(IAppDbContext db)
    : IRequestHandler<ReportActuatorStatesCommand, Unit>
{
    public async Task<Unit> Handle(
        ReportActuatorStatesCommand request, CancellationToken ct)
    {
        var ids = request.States.Select(s => s.ActuatorId).ToArray();
        var devices = await db.Actuators
            .Where(a => ids.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, ct);

        if (devices.Count != ids.Length)
            throw new NotFoundException("Jedan ili više aktuatora ne postoji.");

        var now = DateTime.UtcNow;
        foreach (var state in request.States)
        {
            var actuator = devices[state.ActuatorId];
            actuator.IsOn = state.IsOn!.Value;
            actuator.LastUpdatedAt = now;
        }

        // Isti WriteGate kao za ručne komande. Ne mijenjamo IsEnabled ni Pending.
        await db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
