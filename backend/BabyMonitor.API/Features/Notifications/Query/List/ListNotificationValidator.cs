using FluentValidation;
using BabyMonitor.API.Common.Pagination;

namespace BabyMonitor.API.Features.Notifications.Query.List;

public class ListNotificationValidator : PageRequestValidator<ListNotificationQuery>
{
    public ListNotificationValidator()
    {

    }
}
