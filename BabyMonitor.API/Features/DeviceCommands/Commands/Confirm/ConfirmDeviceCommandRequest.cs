using BabyMonitor.API.Common.Behaviors;
using MediatR;
using System.Text.Json.Serialization;

namespace BabyMonitor.API.Features.DeviceCommands.Commands.Confirm;

public class ConfirmDeviceCommandRequest : IRequest<Unit>, IWriteRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public bool? Succeeded { get; set; }
    public bool? ActualState { get; set; }
}
