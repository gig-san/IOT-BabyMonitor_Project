using BabyMonitor.API.Common.Pagination;
using MediatR;

namespace BabyMonitor.API.Features.SensorReadings.Query.GetHistory
{
    public class GetHistorySensorReadingQuery: PageRequest,IRequest<PageResult<GetHistorySensorReadingDto>>
    {
        public int? SensorId { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }
}
