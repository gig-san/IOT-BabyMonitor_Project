using BabyMonitor.API.Common.Behaviors;
using BabyMonitor.API.Enums;
using MediatR;

namespace BabyMonitor.API.Features.Actuators.Commands.Create;

public class CreateActuatorCommand : IRequest<int>, IWriteRequest
{
    public string Name { get; set; } = string.Empty;
    public ActuatorType? Type { get; set; }
}