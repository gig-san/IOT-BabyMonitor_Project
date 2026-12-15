using FluentValidation;

namespace BabyMonitor.API.Features.Notifications.Commands.MarkRead;

public class MarkNotificationReadValidator : AbstractValidator<MarkNotificationReadCommand>
{
    public MarkNotificationReadValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID mora biti veći od 0.");
    }
}
