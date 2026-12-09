using BabyMonitor.API.Features.MonitorSettings.Commands.Update;
using BabyMonitor.API.Features.MonitorSettings.Query.Get;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BabyMonitor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MonitorSettingsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GetMonitorSettingsDto>> Get(CancellationToken ct)
        => Ok(await sender.Send(new GetMonitorSettingsQuery(), ct));

    [HttpPut]
    public async Task<IActionResult> Update(UpdateMonitorSettingsCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
        return NoContent();
    }
}
