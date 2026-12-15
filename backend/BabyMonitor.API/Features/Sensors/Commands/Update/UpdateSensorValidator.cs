using FluentValidation;

namespace BabyMonitor.API.Features.Sensors.Commands.Update;

public class UpdateSensorValidator : AbstractValidator<UpdateSensorCommand>
{
    public UpdateSensorValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID mora biti veći od 0.");
        RuleFor(x => x.IsEnabled).NotNull();
    }
}
