using FluentValidation;
using BabyMonitor.API.Common.Pagination;

namespace BabyMonitor.API.Features.DeviceCommands.Query.GetHistory;

public class GetHistoryDeviceCommandValidator : PageRequestValidator<GetHistoryDeviceCommandQuery>
{
    public GetHistoryDeviceCommandValidator()
    {
        RuleFor(x => x.ActuatorId).GreaterThan(0).When(x => x.ActuatorId.HasValue);
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
    }
}
