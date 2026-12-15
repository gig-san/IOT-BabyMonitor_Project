using BabyMonitor.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Features.SensorReadings.Query.GetLatest
{
    public class GetLatestSensorReadingHandler(IAppDbContext db)
    : IRequestHandler<GetLatestSensorReadingQuery,
        List<GetLatestSensorReadingDto>>
    {
        public async Task<List<GetLatestSensorReadingDto>> Handle(
            GetLatestSensorReadingQuery request,
            CancellationToken cancellationToken)
        {
            var result = await db.Sensors
                .AsNoTracking()
                .Where(x => x.IsEnabled)
                .OrderBy(x => x.Id)
                .Select(x => new GetLatestSensorReadingDto(
                    x.Id,
                    x.Name,
                    x.Unit,

                    db.SensorReadings
                        .Where(r => r.SensorId == x.Id)
                        .OrderByDescending(r => r.RecordedAt)
                        .ThenByDescending(r => r.Id)
                        .Select(r => (double?)r.Value)
                        .FirstOrDefault(),

                    db.SensorReadings
                        .Where(r => r.SensorId == x.Id)
                        .OrderByDescending(r => r.RecordedAt)
                        .ThenByDescending(r => r.Id)
                        .Select(r => (DateTime?)r.RecordedAt)
                        .FirstOrDefault()
                ))
                .ToListAsync(cancellationToken);

            return result;
        }
    }
}
