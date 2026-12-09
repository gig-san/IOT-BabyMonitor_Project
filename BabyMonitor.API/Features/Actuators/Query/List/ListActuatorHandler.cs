using BabyMonitor.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Features.Actuators.Queries.List;

public class ListActuatorHandler(IAppDbContext db)
    : IRequestHandler<ListActuatorQuery, List<ListActuatorDto>>
{
    public async Task<List<ListActuatorDto>> Handle(
        ListActuatorQuery request,
        CancellationToken cancellationToken)
    {
        var actuators = await db.Actuators
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new ListActuatorDto(
                x.Id,
                x.Name,
                x.Type,
                x.IsEnabled,
                x.IsOn,
                x.LastUpdatedAt

            ))
            .ToListAsync(cancellationToken);

        return actuators;
    }
}