using MediatR;

namespace BabyMonitor.API.Features.DeviceCommands.Query.GetPending;

public class GetPendingDeviceCommandQuery : IRequest<List<DeviceCommandDto>>
{

}
