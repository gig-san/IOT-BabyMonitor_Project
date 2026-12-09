using MediatR;
using BabyMonitor.API.Common.Pagination;
using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Features.DeviceCommands.Query.GetHistory;

public class GetHistoryDeviceCommandQuery : PageRequest, IRequest<PageResult<DeviceCommandDto>>
{
    public int? ActuatorId { get; set; }
    public CommandStatus? Status { get; set; }
}
