using BabyMonitor.API.Common.Pagination;
using BabyMonitor.API.Features.SensorReadings.Commands.Create;
using BabyMonitor.API.Features.SensorReadings.Query.GetHistory;
using BabyMonitor.API.Features.SensorReadings.Query.GetLatest;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BabyMonitor.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorReadingsController(ISender sender): ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateSensorReadingCommand command, CancellationToken ct)
        {
         
                var result = await sender.Send(command, ct);
                return StatusCode(201, result);
           
        }

        [HttpGet("history")]
        public async Task<ActionResult<PageResult<GetHistorySensorReadingDto>>> GetHistory([FromQuery] GetHistorySensorReadingQuery query,CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);

            return Ok(result);
        }

        [HttpGet("latest")]
        public async Task<ActionResult<List<GetLatestSensorReadingDto>>> GetLatest(CancellationToken cancellationToken)
        {
            var result = await sender.Send(
                new GetLatestSensorReadingQuery(),
                cancellationToken);

            return Ok(result);
        }
    }
}
