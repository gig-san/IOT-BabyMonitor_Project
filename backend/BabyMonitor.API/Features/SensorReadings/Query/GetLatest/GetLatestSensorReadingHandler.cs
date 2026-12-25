using BabyMonitor.API.Data;
using BabyMonitor.API.Common;
using BabyMonitor.API.Enums;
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
                        .FirstOrDefault(),

                    x.Type == SensorType.Sound
                        ? db.Notifications
                            .Where(n => n.Title == LongSoundEvent.Title &&
                                        n.SensorReading != null &&
                                        n.SensorReading.SensorId == x.Id)
                            .OrderByDescending(n => n.Id)
                            .Select(n => (int?)n.Id)
                            .FirstOrDefault()
                        : null,

                    x.Type == SensorType.Sound
                        ? db.Notifications
                            .Where(n => n.Title == LongSoundEvent.Title &&
                                        n.SensorReading != null &&
                                        n.SensorReading.SensorId == x.Id)
                            .OrderByDescending(n => n.Id)
                            .Select(n => (DateTime?)n.CreatedAt)
                            .FirstOrDefault()
                        : null
                ))
                .ToListAsync(cancellationToken);

            return result;
        }
    }
}
