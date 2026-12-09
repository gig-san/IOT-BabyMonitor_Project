using BabyMonitor.API.Entities;
using BabyMonitor.API.Enums;
using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Sensor> Sensors => Set<Sensor>();
    public DbSet<SensorReading> SensorReadings => Set<SensorReading>();
    public DbSet<Actuator> Actuators => Set<Actuator>();
    public DbSet<DeviceCommand> DeviceCommands => Set<DeviceCommand>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<MonitorSettings> MonitorSettings => Set<MonitorSettings>();
    public DbSet<AutomationRule> AutomationRules => Set<AutomationRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SensorReading>().HasOne(x => x.Sensor)
            .WithMany(x => x.Readings).HasForeignKey(x => x.SensorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DeviceCommand>().HasOne(x => x.Actuator)
            .WithMany(x => x.Commands).HasForeignKey(x => x.ActuatorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Notification>().HasOne(x => x.SensorReading)
            .WithMany(x => x.Notifications).HasForeignKey(x => x.SensorReadingId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AutomationRule>().HasOne(x => x.Sensor)
            .WithMany(x => x.Rules).HasForeignKey(x => x.SensorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AutomationRule>().HasOne(x => x.Actuator)
            .WithMany(x => x.Rules).HasForeignKey(x => x.ActuatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SensorReading>().HasIndex(x => new { x.SensorId, x.RecordedAt });
        modelBuilder.Entity<DeviceCommand>().HasIndex(x => new { x.Status, x.CreatedAt });
        modelBuilder.Entity<Notification>().HasIndex(x => x.CreatedAt);
        modelBuilder.Entity<Sensor>().HasIndex(x => x.Type).IsUnique();
        modelBuilder.Entity<Actuator>().HasIndex(x => x.Type);
        modelBuilder.Entity<MonitorSettings>().ToTable(t => t.HasCheckConstraint(
        "CK_MonitorSettings_ReadingInterval",
        "ReadingIntervalSeconds > 0"));
        modelBuilder.Entity<Sensor>()
    .ToTable(t =>
    {
        t.HasCheckConstraint(
            "CK_Sensor_Name",
            "length(trim(Name)) > 0");

        t.HasCheckConstraint(
            "CK_Sensor_Unit",
            "length(trim(Unit)) > 0");

        t.HasCheckConstraint(
            "CK_Sensor_Type",
            "Type IN (0, 1, 2, 3)");
    });

        modelBuilder.Entity<Actuator>()
            .ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Actuator_Name",
                    "length(trim(Name)) > 0");

                t.HasCheckConstraint(
                    "CK_Actuator_Type",
                    "Type IN (0, 1, 2)");
            });

        modelBuilder.Entity<DeviceCommand>()
            .ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_DeviceCommand_Status",
                    "Status IN (0, 1, 2, 3)");

                t.HasCheckConstraint(
                    "CK_DeviceCommand_Source",
                    "Source IN (0, 1)");
            });

        modelBuilder.Entity<Notification>()
            .ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Notification_Title",
                    "length(trim(Title)) > 0");

                t.HasCheckConstraint(
                    "CK_Notification_Message",
                    "length(trim(Message)) > 0");

                t.HasCheckConstraint(
                    "CK_Notification_Severity",
                    "Severity IN (0, 1)");
            });

        modelBuilder.Entity<AutomationRule>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_AutomationRule_ComparisonType",
                "ComparisonType IN (0, 1)"));



        // Seed: katalog komponenti, ne stvarna mjerenja.
        modelBuilder.Entity<Sensor>().HasData(
            new Sensor { Id = 1, Name = "Temperatura", Type = SensorType.Temperature, Unit = "°C", IsEnabled = true },
            new Sensor { Id = 2, Name = "Svjetlost", Type = SensorType.Light, Unit = "lx", IsEnabled = true },
            new Sensor { Id = 3, Name = "Zvuk", Type = SensorType.Sound, Unit = "ADC (relativno)", IsEnabled = true },
            new Sensor { Id = 4, Name = "Signal senzora zraka", Type = SensorType.AirQuality, Unit = "ADC (relativno)", IsEnabled = false });
        modelBuilder.Entity<Actuator>().HasData(
            new Actuator { Id = 1, Name = "Svjetlo", Type = ActuatorType.Light, IsEnabled = false },
            new Actuator { Id = 2, Name = "Ventilator", Type = ActuatorType.Fan, IsEnabled = false },
            new Actuator { Id = 3, Name = "Uspavanka", Type = ActuatorType.Buzzer, IsEnabled = false });
        modelBuilder.Entity<MonitorSettings>().HasData(
            new MonitorSettings { Id = 1, IsAutomaticMode = false, NotificationsEnabled = true, ReadingIntervalSeconds = 5 });
        // Pravila ćemo dodati nakon testiranja; bez unaprijed zadanih sigurnosnih pragova.
    }
}
