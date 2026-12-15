using BabyMonitor.API.Common.Pagination;
using BabyMonitor.API.Features.Notifications;
using BabyMonitor.API.Features.Notifications.Commands.MarkRead;
using BabyMonitor.API.Features.Notifications.Query.List;
using BabyMonitor.API.Features.Notifications.Query.GetUnreadCount;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BabyMonitor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PageResult<NotificationDto>>> List(
        [FromQuery] ListNotificationQuery query, CancellationToken ct)
        => Ok(await sender.Send(query, ct));

    [HttpGet("unread-count")]
    public async Task<ActionResult<int>> GetUnreadCount(CancellationToken ct)
        => Ok(await sender.Send(new GetUnreadNotificationCountQuery(), ct));

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkRead(int id, CancellationToken ct)
    {
        await sender.Send(new MarkNotificationReadCommand { Id = id }, ct);
        return NoContent();
    }
}
