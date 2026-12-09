using FluentValidation;

namespace BabyMonitor.API.Features.DeviceCommands.Commands.Cancel;

public class CancelDeviceCommandValidator : AbstractValidator<CancelDeviceCommandRequest>
{
    public CancelDeviceCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID mora biti veći od 0.");
    }
}
