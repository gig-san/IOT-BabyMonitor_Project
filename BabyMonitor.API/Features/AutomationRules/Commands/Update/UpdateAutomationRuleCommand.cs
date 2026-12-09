using BabyMonitor.API.Common.Behaviors;
using MediatR;
using System.Text.Json.Serialization;
using BabyMonitor.API.Enums;

namespace BabyMonitor.API.Features.AutomationRules.Commands.Update;

public class UpdateAutomationRuleCommand : IRequest<Unit>, IWriteRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public int SensorId { get; set; }
    public int ActuatorId { get; set; }
    public double? Threshold { get; set; }
    public ComparisonType? ComparisonType { get; set; }
    public bool? DesiredState { get; set; }
    public bool? IsEnabled { get; set; }
}
