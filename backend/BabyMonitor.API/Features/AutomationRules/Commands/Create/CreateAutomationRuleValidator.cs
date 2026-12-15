using FluentValidation;

namespace BabyMonitor.API.Features.AutomationRules.Commands.Create;

public class CreateAutomationRuleValidator : AbstractValidator<CreateAutomationRuleCommand>
{
    public CreateAutomationRuleValidator()
    {
        RuleFor(x => x.SensorId).GreaterThan(0);
        RuleFor(x => x.ActuatorId).GreaterThan(0);
        RuleFor(x => x.Threshold).Cascade(CascadeMode.Stop).NotNull()
            .Must(value => double.IsFinite(value!.Value));
        RuleFor(x => x.ComparisonType).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.DesiredState).NotNull();
        RuleFor(x => x.IsEnabled).NotNull();
    }
}
