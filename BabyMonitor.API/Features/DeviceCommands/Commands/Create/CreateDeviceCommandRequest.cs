using BabyMonitor.API.Common.Behaviors;
using MediatR;

namespace BabyMonitor.API.Features.DeviceCommands.Commands.Create;

public class CreateDeviceCommandRequest : IRequest<int>, IWriteRequest
{
    public int ActuatorId { get; set; }
    public bool? DesiredState { get; set; }
}
