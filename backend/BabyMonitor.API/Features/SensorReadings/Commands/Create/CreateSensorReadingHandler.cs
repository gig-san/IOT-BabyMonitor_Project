using BabyMonitor.API.Data;
using BabyMonitor.API.Entities;
using BabyMonitor.API.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BabyMonitor.API.Services;
using BabyMonitor.API.Enums;
using BabyMonitor.API.Common;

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

        if (request.LongSoundDetected && sensor.Type != SensorType.Sound)
            throw new BadRequestException("Dugotrajan zvuk se prijavljuje samo za senzor zvuka.");

        var reading = new SensorReading
        {
            SensorId = request.SensorId,
            Value = request.Value!.Value,
            RecordedAt = DateTime.UtcNow
        };

        db.SensorReadings.Add(reading);

        // Događaj upisujemo u postojeću tabelu Notifications, bez migracije.
        // Ostaje dostupan i ako frontend propusti upravo ovo mjerenje.
        if (request.LongSoundDetected)
        {
            db.Notifications.Add(new Notification
            {
                SensorReading = reading,
                Title = LongSoundEvent.Title,
                Message = "ESP32 je detektovao dugotrajan zvuk. Provjeri bebu prije potvrde.",
                Severity = NotificationSeverity.Info,
                IsRead = false,
                CreatedAt = reading.RecordedAt
            });
        }

        await automation.EvaluateAsync(reading, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);

        return reading.Id;
    }
}