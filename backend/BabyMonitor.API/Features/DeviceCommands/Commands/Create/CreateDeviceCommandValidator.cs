using FluentValidation;

namespace BabyMonitor.API.Features.DeviceCommands.Commands.Create;

public class CreateDeviceCommandValidator : AbstractValidator<CreateDeviceCommandRequest>
{
    public CreateDeviceCommandValidator()
    {
        RuleFor(x => x.ActuatorId).GreaterThan(0);
        RuleFor(x => x.DesiredState).NotNull();
    }
}
