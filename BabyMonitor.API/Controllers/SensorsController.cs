using BabyMonitor.API.Features.Sensors.Commands.Update;
using BabyMonitor.API.Features.Sensors.Query.List;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BabyMonitor.API.Controllers;

[ApiController]
[Route("api/sensors")]
public class SensorsController(ISender sender) : ControllerBase
{
    
    [HttpGet]
    public async Task<ActionResult<List<ListSensorDto>>> GetAll(CancellationToken ct)
    {
        var result = await sender.Send(new ListSensorQuery(), ct);
        return Ok(result);
    }

    [HttpPut("{id}/availability")]
    public async Task<IActionResult> UpdateAvailability(int id, UpdateSensorCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }
}
