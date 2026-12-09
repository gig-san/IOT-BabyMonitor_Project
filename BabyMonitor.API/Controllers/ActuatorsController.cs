using BabyMonitor.API.Features.Actuators.Commands.Create;
using BabyMonitor.API.Features.Actuators.Commands.Update;
using BabyMonitor.API.Features.Actuators.Queries.List;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BabyMonitor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActuatorsController(ISender sender)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ListActuatorDto>>> List(
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ListActuatorQuery(),
            cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(
    CreateActuatorCommand command,
    CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);

        return StatusCode(201, id);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
    int id,
    UpdateActuatorCommand command,
    CancellationToken cancellationToken)
    {
        command.Id = id;
        await sender.Send(command, cancellationToken);
        return NoContent();
    }
}