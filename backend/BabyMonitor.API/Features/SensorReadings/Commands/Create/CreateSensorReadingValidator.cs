using FluentValidation;

namespace BabyMonitor.API.Features.SensorReadings.Commands.Create;

public class CreateSensorReadingValidator
    : AbstractValidator<CreateSensorReadingCommand>
{
    public CreateSensorReadingValidator()
    {
        RuleFor(x => x.SensorId)
            .GreaterThan(0)
            .WithMessage("ID senzora mora biti veći od 0.");

        RuleFor(x => x.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Vrijednost je obavezna.")
            .Must(value => double.IsFinite(value!.Value))
            .WithMessage("Vrijednost mora biti konačan broj.");
    }
}