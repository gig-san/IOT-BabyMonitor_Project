using BabyMonitor.API.Data;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Features.AutomationRules.Query.List;

public class ListAutomationRuleHandler(IAppDbContext db) : IRequestHandler<ListAutomationRuleQuery, List<ListAutomationRuleDto>>
{
    public async Task<List<ListAutomationRuleDto>> Handle(ListAutomationRuleQuery request, CancellationToken ct)
    {
        return await db.AutomationRules.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new ListAutomationRuleDto(
                x.Id,
                x.SensorId,
                x.Sensor.Name,
                x.ActuatorId, 
                x.Actuator.Name, 
                x.Threshold,
                x.ComparisonType,
                x.DesiredState, 
                x.IsEnabled)).ToListAsync(ct);
    }
}
