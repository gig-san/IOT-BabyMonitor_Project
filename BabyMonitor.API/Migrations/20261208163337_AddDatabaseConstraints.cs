using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BabyMonitor.API.Migrations
{
    /// <inheritdoc />
    public partial class AddDatabaseConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Sensor_Name",
                table: "Sensors",
                sql: "length(trim(Name)) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Sensor_Type",
                table: "Sensors",
                sql: "Type IN (0, 1, 2, 3)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Sensor_Unit",
                table: "Sensors",
                sql: "length(trim(Unit)) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Notification_Message",
                table: "Notifications",
                sql: "length(trim(Message)) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Notification_Severity",
                table: "Notifications",
                sql: "Severity IN (0, 1)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Notification_Title",
                table: "Notifications",
                sql: "length(trim(Title)) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MonitorSettings_ReadingInterval",
                table: "MonitorSettings",
                sql: "ReadingIntervalSeconds > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_DeviceCommand_Source",
                table: "DeviceCommands",
                sql: "Source IN (0, 1)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_DeviceCommand_Status",
                table: "DeviceCommands",
                sql: "Status IN (0, 1, 2, 3)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_AutomationRule_ComparisonType",
                table: "AutomationRules",
                sql: "ComparisonType IN (0, 1)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Actuator_Name",
                table: "Actuators",
                sql: "length(trim(Name)) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Actuator_Type",
                table: "Actuators",
                sql: "Type IN (0, 1, 2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Sensor_Name",
                table: "Sensors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Sensor_Type",
                table: "Sensors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Sensor_Unit",
                table: "Sensors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Notification_Message",
                table: "Notifications");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Notification_Severity",
                table: "Notifications");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Notification_Title",
                table: "Notifications");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MonitorSettings_ReadingInterval",
                table: "MonitorSettings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_DeviceCommand_Source",
                table: "DeviceCommands");

            migrationBuilder.DropCheckConstraint(
                name: "CK_DeviceCommand_Status",
                table: "DeviceCommands");

            migrationBuilder.DropCheckConstraint(
                name: "CK_AutomationRule_ComparisonType",
                table: "AutomationRules");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Actuator_Name",
                table: "Actuators");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Actuator_Type",
                table: "Actuators");
        }
    }
}
