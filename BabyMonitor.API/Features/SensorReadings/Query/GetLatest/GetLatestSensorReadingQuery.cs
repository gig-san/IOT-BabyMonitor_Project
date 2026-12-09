using MediatR;

namespace BabyMonitor.API.Features.SensorReadings.Query.GetLatest
{
    public class GetLatestSensorReadingQuery
    : IRequest<List<GetLatestSensorReadingDto>>
    {
    }
}
