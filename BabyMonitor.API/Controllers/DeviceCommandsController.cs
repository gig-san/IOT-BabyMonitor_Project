using BabyMonitor.API.Common.Pagination;
using BabyMonitor.API.Features.DeviceCommands;
using BabyMonitor.API.Features.DeviceCommands.Commands.Create;
using BabyMonitor.API.Features.DeviceCommands.Commands.Confirm;
using BabyMonitor.API.Features.DeviceCommands.Commands.Cancel;
using BabyMonitor.API.Features.DeviceCommands.Query.GetHistory;
using BabyMonitor.API.Features.DeviceCommands.Query.GetPending;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BabyMonitor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeviceCommandsController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateDeviceCommandRequest command, CancellationToken ct)
        => StatusCode(201, await sender.Send(command, ct));

    [HttpGet("pending")]
    public async Task<ActionResult<List<DeviceCommandDto>>> GetPending(CancellationToken ct)
        => Ok(await sender.Send(new GetPendingDeviceCommandQuery(), ct));

    [HttpGet("history")]
    public async Task<ActionResult<PageResult<DeviceCommandDto>>> GetHistory(
        [FromQuery] GetHistoryDeviceCommandQuery query, CancellationToken ct)
        => Ok(await sender.Send(query, ct));

    [HttpPut("{id}/confirm")]
    public async Task<IActionResult> Confirm(int id, ConfirmDeviceCommandRequest command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        await sender.Send(new CancelDeviceCommandRequest { Id = id }, ct);
        return NoContent();
    }
}
