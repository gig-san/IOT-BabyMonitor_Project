using BabyMonitor.API.Common.Behaviors;
using MediatR;
using System.Text.Json.Serialization;

namespace BabyMonitor.API.Features.Sensors.Commands.Update;

public class UpdateSensorCommand : IRequest<Unit>, IWriteRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public bool? IsEnabled { get; set; }
}
