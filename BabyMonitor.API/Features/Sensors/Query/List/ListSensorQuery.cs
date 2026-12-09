using MediatR;

namespace BabyMonitor.API.Features.Sensors.Query.List
{
    public class ListSensorQuery:IRequest<List<ListSensorDto>>
    {
    }
}
