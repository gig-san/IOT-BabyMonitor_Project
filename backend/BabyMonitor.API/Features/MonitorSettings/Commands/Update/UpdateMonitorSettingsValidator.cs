using FluentValidation;

namespace BabyMonitor.API.Features.MonitorSettings.Commands.Update;

public class UpdateMonitorSettingsValidator : AbstractValidator<UpdateMonitorSettingsCommand>
{
    public UpdateMonitorSettingsValidator()
    {
        RuleFor(x => x.IsAutomaticMode).NotNull();
        RuleFor(x => x.NotificationsEnabled).NotNull();
        RuleFor(x => x.ReadingIntervalSeconds).Cascade(CascadeMode.Stop)
            .NotNull().InclusiveBetween(1, 3600)
            .WithMessage("Interval mora biti između 1 i 3600 sekundi.");
    }
}
