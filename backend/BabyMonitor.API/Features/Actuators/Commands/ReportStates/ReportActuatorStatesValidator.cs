using FluentValidation;

namespace BabyMonitor.API.Features.Actuators.Commands.ReportStates;

public sealed class ReportActuatorStatesValidator
    : AbstractValidator<ReportActuatorStatesCommand>
{
    public ReportActuatorStatesValidator()
    {
        RuleFor(x => x.States)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Pošalji stanje najmanje jednog aktuatora.")
            .Must(states => states.All(s => s is not null))
            .WithMessage("Nedostaje podatak o aktuatoru.")
            .Must(states => states.Select(s => s.ActuatorId).Distinct().Count() == states.Count)
            .WithMessage("Svaki aktuator može se navesti samo jednom.");

        RuleForEach(x => x.States).ChildRules(state =>
        {
            state.RuleFor(x => x.ActuatorId).GreaterThan(0);
            state.RuleFor(x => x.IsOn).NotNull();
        });
    }
}
