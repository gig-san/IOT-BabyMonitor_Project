using MediatR;
using BabyMonitor.API.Common.Pagination;

namespace BabyMonitor.API.Features.Notifications.Query.List;

public class ListNotificationQuery : PageRequest, IRequest<PageResult<NotificationDto>>
{
    public bool? IsRead { get; set; }
}
