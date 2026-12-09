using BabyMonitor.API.Data;
using BabyMonitor.API.Entities;
using BabyMonitor.API.Enums;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Services;

public class DeviceCommandService(IAppDbContext db)
{
    public Task<DeviceCommand?> FindPendingAsync(int actuatorId, CancellationToken ct)
        => db.DeviceCommands.FirstOrDefaultAsync(x => x.ActuatorId == actuatorId
            && x.Status == CommandStatus.Pending, ct);


    public DeviceCommand Queue(int actuatorId, bool desiredState, CommandSource source)
    {
        var command = new DeviceCommand
        {
            ActuatorId = actuatorId,
            DesiredState = desiredState,
            Source = source,
            Status = CommandStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        db.DeviceCommands.Add(command);
        return command;
    }

    public async Task CancelAutomaticAsync(int? actuatorId, CancellationToken ct)
    {
        var query = db.DeviceCommands.Where(x => x.Status == CommandStatus.Pending
            && x.Source == CommandSource.Automatic);

        if (actuatorId.HasValue)
            query = query.Where(x => x.ActuatorId == actuatorId.Value);

        foreach (var command in await query.ToListAsync(ct))
            command.Status = CommandStatus.Cancelled;
    }
}
