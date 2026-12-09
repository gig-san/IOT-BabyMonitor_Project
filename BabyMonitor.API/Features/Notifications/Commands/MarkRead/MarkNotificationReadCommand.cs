using BabyMonitor.API.Common.Behaviors;
using MediatR;
using System.Text.Json.Serialization;

namespace BabyMonitor.API.Features.Notifications.Commands.MarkRead;

public class MarkNotificationReadCommand : IRequest<Unit>, IWriteRequest
{
    [JsonIgnore]
    public int Id { get; set; }
}
