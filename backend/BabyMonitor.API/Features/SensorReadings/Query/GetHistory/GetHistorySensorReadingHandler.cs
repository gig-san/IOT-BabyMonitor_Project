using BabyMonitor.API.Common.Pagination;
using BabyMonitor.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Features.SensorReadings.Query.GetHistory
{
    public class GetHistorySensorReadingHandler(IAppDbContext db)
     : IRequestHandler<GetHistorySensorReadingQuery,
         PageResult<GetHistorySensorReadingDto>>
    {
        public async Task<PageResult<GetHistorySensorReadingDto>> Handle(
            GetHistorySensorReadingQuery request,
            CancellationToken cancellationToken)
        {
            var query = db.SensorReadings.AsNoTracking();

            if (request.SensorId.HasValue)
                query = query.Where(x =>
                    x.SensorId == request.SensorId.Value);

            if (request.From.HasValue)
                query = query.Where(x =>
                    x.RecordedAt >= request.From.Value);

            if (request.To.HasValue)
                query = query.Where(x =>
                    x.RecordedAt <= request.To.Value);

            var result = await query
                .OrderByDescending(x => x.RecordedAt)
                .ThenByDescending(x => x.Id)
                .Select(x => new GetHistorySensorReadingDto(
                    x.Id,
                    x.SensorId,
                    x.Value,
                    x.RecordedAt
                ))
                .ToPagedResultAsync(request, cancellationToken);

            return result;
        }
    }
}
