using BabyMonitor.API.Common.Behaviors;
using MediatR;
using System.Text.Json.Serialization;

namespace BabyMonitor.API.Features.Actuators.Commands.Update;

public class UpdateActuatorCommand : IRequest<Unit>, IWriteRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool? IsEnabled { get; set; }
}