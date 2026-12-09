using BabyMonitor.API.Common.Behaviors;
using MediatR;
using System.Text.Json.Serialization;

namespace BabyMonitor.API.Features.DeviceCommands.Commands.Cancel;

public class CancelDeviceCommandRequest : IRequest<Unit>, IWriteRequest
{
    [JsonIgnore]
    public int Id { get; set; }
}
