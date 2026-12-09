using BabyMonitor.API.Data;
using BabyMonitor.API.Entities;
using BabyMonitor.API.Enums;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Services;

// Demonstracijska logika; ne procjenjuje sigurnost ili zdravlje bebe.
// Poziva se iz CreateSensorReadingHandler-a prije jednog zajedničkog SaveChangesAsync.
public class AutomationService(IAppDbContext db, DeviceCommandService commands)
{
    private static bool Matches(AutomationRule rule, double value)
    {
        if (rule.ComparisonType == ComparisonType.LessThan)
            return value < rule.Threshold;

        if (rule.ComparisonType == ComparisonType.GreaterThan)
            return value > rule.Threshold;

        return false;
    }

    public async Task EvaluateAsync(SensorReading reading, CancellationToken ct)
    {
        var settings = await db.MonitorSettings.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == 1, ct);

        if (settings == null)
            return;

        var rules = await db.AutomationRules.AsNoTracking()
            .Include(x => x.Sensor)
            .Include(x => x.Actuator)
            .Where(x => x.IsEnabled && x.Sensor.IsEnabled)
            .OrderBy(x => x.Id).ToListAsync(ct);

        var relevant = rules.Where(x => x.SensorId == reading.SensorId).ToList();

        if (relevant.Count == 0)
            return;

      
        var previous = await db.SensorReadings.AsNoTracking()
            .Where(x => x.SensorId == reading.SensorId)
            .OrderByDescending(x => x.RecordedAt).ThenByDescending(x => x.Id)
            .Select(x => (double?)x.Value).FirstOrDefaultAsync(ct);

        
        if (settings.NotificationsEnabled)
        {
            foreach (var rule in relevant)
            {
                if (!Matches(rule, reading.Value) ||
                    (previous.HasValue && Matches(rule, previous.Value)))
                    continue;
                db.Notifications.Add(new Notification
                {
                    SensorReading = reading,
                    Title = "Demonstracijsko pravilo aktivirano",
                    Message = $"{rule.Sensor.Name}: {reading.Value:G} {rule.Sensor.Unit}; pravilo #{rule.Id}.",
                    Severity = NotificationSeverity.Info,
                    IsRead = false,
                    CreatedAt = reading.RecordedAt
                });
            }
        }

        if (!settings.IsAutomaticMode)
            return;

    
        var latestValues = new Dictionary<int, double?> 
        { [reading.SensorId] = reading.Value };

        var now = DateTime.UtcNow;
        var freshSince = now.AddSeconds(-Math.Max(30, settings.ReadingIntervalSeconds * 3.0));

        foreach (var actuatorId in relevant.Where(x => x.Actuator.IsEnabled).Select(x => x.ActuatorId).Distinct())
        {
            var actuatorRules = rules.Where(x => x.ActuatorId == actuatorId).ToList();
            var desiredStates = new HashSet<bool>();
            var missingData = false;
            foreach (var rule in actuatorRules)
            {
                if (!latestValues.TryGetValue(rule.SensorId, out var value))
                {
                    value = await db.SensorReadings.AsNoTracking()
                        .Where(x => x.SensorId == rule.SensorId && x.RecordedAt >= freshSince)
                        .OrderByDescending(x => x.RecordedAt).ThenByDescending(x => x.Id)
                        .Select(x => (double?)x.Value).FirstOrDefaultAsync(ct);
                    latestValues[rule.SensorId] = value;
                }
                if (!value.HasValue) { missingData = true; continue; }
                if (Matches(rule, value.Value)) desiredStates.Add(rule.DesiredState);
            }

            var pending = await commands.FindPendingAsync(actuatorId, ct);
            if (pending?.Source == CommandSource.Manual) continue;

            // Privremeni prioritet ručne komande (60 s od zadnjeg zahtjeva ili potvrde).
            var manualSince = now.AddSeconds(-60);
            var recentManual = await db.DeviceCommands.AsNoTracking().AnyAsync(x =>
                x.ActuatorId == actuatorId && x.Source == CommandSource.Manual &&
                (x.CreatedAt >= manualSince || (x.ExecutedAt != null && x.ExecutedAt >= manualSince)), ct);
            if (recentManual || missingData || desiredStates.Count != 1)
            {
                if (pending != null) pending.Status = CommandStatus.Cancelled;
                continue;
            }

            var desired = desiredStates.Single();
            if (pending != null)
            {
                if (pending.DesiredState == desired) continue;
                pending.Status = CommandStatus.Cancelled;
            }

            var actuator = actuatorRules[0].Actuator;
            if (actuator.IsOn != desired)
                commands.Queue(actuatorId, desired, CommandSource.Automatic);
        }
    }
}
