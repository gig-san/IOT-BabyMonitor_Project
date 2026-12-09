using BabyMonitor.API.Data;
using BabyMonitor.API.Entities;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Services;

namespace BabyMonitor.API.Features.SensorReadings.Commands.Create;

public class CreateSensorReadingHandler(
    IAppDbContext db,
    AutomationService automation)
    : IRequestHandler<CreateSensorReadingCommand, int>
{
    public async Task<int> Handle(
        CreateSensorReadingCommand request,
        CancellationToken cancellationToken)
    {
        var sensor = await db.Sensors
            .FirstOrDefaultAsync(
                x => x.Id == request.SensorId,
                cancellationToken);

        if (sensor == null)
            throw new NotFoundException("Senzor ne postoji.");

        if (!sensor.IsEnabled)
            throw new BadRequestException("Senzor nije aktivan.");

        var reading = new SensorReading
        {
            SensorId = request.SensorId,
            Value = request.Value!.Value,
            RecordedAt = DateTime.UtcNow
        };

        db.SensorReadings.Add(reading);

        await automation.EvaluateAsync(reading, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);

        return reading.Id;
    }
}