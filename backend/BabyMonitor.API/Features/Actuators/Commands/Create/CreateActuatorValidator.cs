using FluentValidation;

namespace BabyMonitor.API.Features.Actuators.Commands.Create;

public class CreateActuatorValidator
    : AbstractValidator<CreateActuatorCommand>
{
    public CreateActuatorValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Naziv aktuatora je obavezan.");

        RuleFor(x => x.Type)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Tip aktuatora je obavezan.")
            .IsInEnum()
            .WithMessage("Tip aktuatora nije validan.");
    }
}