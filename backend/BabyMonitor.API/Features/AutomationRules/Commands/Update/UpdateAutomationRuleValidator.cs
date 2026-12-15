using FluentValidation;

namespace BabyMonitor.API.Features.AutomationRules.Commands.Update;

public class UpdateAutomationRuleValidator : AbstractValidator<UpdateAutomationRuleCommand>
{
    public UpdateAutomationRuleValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID mora biti veći od 0.");
        RuleFor(x => x.SensorId).GreaterThan(0);
        RuleFor(x => x.ActuatorId).GreaterThan(0);
        RuleFor(x => x.Threshold).Cascade(CascadeMode.Stop).NotNull()
            .Must(value => double.IsFinite(value!.Value));
        RuleFor(x => x.ComparisonType).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.DesiredState).NotNull();
        RuleFor(x => x.IsEnabled).NotNull();
    }
}
