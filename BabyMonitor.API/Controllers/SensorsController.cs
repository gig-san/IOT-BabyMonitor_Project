using BabyMonitor.API.Data;
using BabyMonitor.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Controllers;

[ApiController]
[Route("api/sensors")]
public class SensorsController(AppDbContext db) : ControllerBase
{
    // Prvi test: čitanje početnih senzora iz SQLite baze.
    [HttpGet]
    public async Task<ActionResult<List<SensorDto>>> GetAll(CancellationToken ct)
    {
        var sensors = await db.Sensors.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new SensorDto(x.Id, x.Name, x.Type, x.Unit, x.IsEnabled))
            .ToListAsync(ct);
        return Ok(sensors);
    }
}
