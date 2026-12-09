using FluentValidation;

namespace BabyMonitor.API.Features.Actuators.Commands.Update;

public class UpdateActuatorValidator
    : AbstractValidator<UpdateActuatorCommand>
{
    public UpdateActuatorValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("ID aktuatora mora biti veći od 0.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Naziv aktuatora je obavezan.");

        RuleFor(x => x.IsEnabled)
            .NotNull()
            .WithMessage("Dostupnost aktuatora mora biti definisana.");
    }
}