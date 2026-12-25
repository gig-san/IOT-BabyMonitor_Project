using BabyMonitor.API.Features.Actuators.Commands.ReportStates;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BabyMonitor.API.Controllers;

[ApiController]
[Route("api/Actuators/states")]
public class ActuatorStatesController(ISender sender) : ControllerBase
{
    // ESP32 prijavljuje stanje izlaza. Ovaj poziv ne izvršava komande.
    [HttpPut]
    public async Task<IActionResult> Report(
        [FromBody] ReportActuatorStatesCommand command,
        CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return NoContent();
    }
}
