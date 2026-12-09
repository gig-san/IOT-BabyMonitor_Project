using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BabyMonitor.API.Migrations
{
    /// <inheritdoc />
    public partial class AllowMultipleActuatorsOfSameType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Actuators_Type",
                table: "Actuators");

            migrationBuilder.CreateIndex(
                name: "IX_Actuators_Type",
                table: "Actuators",
                column: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Actuators_Type",
                table: "Actuators");

            migrationBuilder.CreateIndex(
                name: "IX_Actuators_Type",
                table: "Actuators",
                column: "Type",
                unique: true);
        }
    }
}
