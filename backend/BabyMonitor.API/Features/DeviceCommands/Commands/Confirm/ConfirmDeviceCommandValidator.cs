using FluentValidation;

namespace BabyMonitor.API.Features.DeviceCommands.Commands.Confirm;

public class ConfirmDeviceCommandValidator : AbstractValidator<ConfirmDeviceCommandRequest>
{
    public ConfirmDeviceCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID mora biti veći od 0.");
        RuleFor(x => x.Succeeded).NotNull();
        RuleFor(x => x.ActualState).NotNull().When(x => x.Succeeded == true)
            .WithMessage("Uspješna komanda mora sadržavati potvrđeno stanje.");
    }
}
