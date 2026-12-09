using BabyMonitor.API.Common.Behaviors;
using MediatR;
using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Features.AutomationRules.Commands.Create;

public class CreateAutomationRuleCommand : IRequest<int>, IWriteRequest
{
    public int SensorId { get; set; }
    public int ActuatorId { get; set; }
    public double? Threshold { get; set; }
    public ComparisonType? ComparisonType { get; set; }
    public bool? DesiredState { get; set; }
    public bool? IsEnabled { get; set; }
}
