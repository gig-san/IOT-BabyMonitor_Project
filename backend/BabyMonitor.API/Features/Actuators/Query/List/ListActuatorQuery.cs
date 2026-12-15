using MediatR;

namespace BabyMonitor.API.Features.Actuators.Queries.List;

public class ListActuatorQuery
    : IRequest<List<ListActuatorDto>>
{
}