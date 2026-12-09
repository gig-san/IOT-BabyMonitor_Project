using BabyMonitor.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Features.Sensors.Query.List
{
    public class ListSensorsHandler(IAppDbContext db) : IRequestHandler<ListSensorQuery, List<ListSensorDto>>
    {
        public async Task<List<ListSensorDto>> Handle(ListSensorQuery request, CancellationToken cancellationToken)
        {
            var sensors = await db.Sensors.AsNoTracking()
            .Select(x => new ListSensorDto(
            
                x.Id,
                x.Name,
                x.Type,
                x.Unit,
                x.IsEnabled
            ))
            .ToListAsync(cancellationToken);

            return sensors;
        }
    }
}
