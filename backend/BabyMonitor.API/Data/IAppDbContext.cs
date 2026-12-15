using BabyMonitor.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Data
{
    public interface IAppDbContext
    {
        DbSet<Sensor> Sensors { get; }
        DbSet<SensorReading> SensorReadings { get; }
        DbSet<Actuator> Actuators { get; }
        DbSet<DeviceCommand> DeviceCommands { get; }
        DbSet<Notification> Notifications { get; }
        DbSet<MonitorSettings> MonitorSettings { get; }
        DbSet<AutomationRule> AutomationRules { get; }


        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
