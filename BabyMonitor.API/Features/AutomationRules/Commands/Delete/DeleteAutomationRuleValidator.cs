using FluentValidation;

namespace BabyMonitor.API.Features.AutomationRules.Commands.Delete;

public class DeleteAutomationRuleValidator : AbstractValidator<DeleteAutomationRuleCommand>
{
    public DeleteAutomationRuleValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID mora biti veći od 0.");
    }
}
