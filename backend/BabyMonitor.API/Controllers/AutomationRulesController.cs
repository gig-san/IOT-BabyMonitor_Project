using BabyMonitor.API.Features.AutomationRules.Commands.Create;
using BabyMonitor.API.Features.AutomationRules.Commands.Update;
using BabyMonitor.API.Features.AutomationRules.Commands.Delete;
using BabyMonitor.API.Features.AutomationRules.Query.List;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BabyMonitor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutomationRulesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ListAutomationRuleDto>>> List(CancellationToken ct)
        => Ok(await sender.Send(new ListAutomationRuleQuery(), ct));

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateAutomationRuleCommand command, CancellationToken ct)
        => StatusCode(201, await sender.Send(command, ct));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateAutomationRuleCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteAutomationRuleCommand { Id = id }, ct);
        return NoContent();
    }
}
