using BabyMonitor.API.Common.Behaviors;
using MediatR;
using System.Text.Json.Serialization;

namespace BabyMonitor.API.Features.AutomationRules.Commands.Delete;

public class DeleteAutomationRuleCommand : IRequest<Unit>, IWriteRequest
{
    [JsonIgnore]
    public int Id { get; set; }
}
