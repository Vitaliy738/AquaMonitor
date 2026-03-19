using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AquaMonitor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ImplementSoftDeleteInBaseEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "WaterUsageReports",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "WaterUsageReports",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "WaterQualityProtocols",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "WaterQualityProtocols",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "WaterManagementWorks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "WaterManagementWorks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Pollutants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Pollutants",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "MonitoringSubjects",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "MonitoringSubjects",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "MonitoringSubjects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "MonitoringObjects",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "MonitoringObjects",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "HydrologicalBalanceActs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "HydrologicalBalanceActs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "EnvironmentalQualityStandards",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "EnvironmentalQualityStandards",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "EcologicalPermits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "EcologicalPermits",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "WaterUsageReports");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "WaterUsageReports");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "WaterQualityProtocols");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "WaterQualityProtocols");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "WaterManagementWorks");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "WaterManagementWorks");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Pollutants");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Pollutants");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "MonitoringSubjects");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "MonitoringSubjects");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "MonitoringSubjects");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "MonitoringObjects");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "MonitoringObjects");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "HydrologicalBalanceActs");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "HydrologicalBalanceActs");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "EnvironmentalQualityStandards");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "EnvironmentalQualityStandards");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "EcologicalPermits");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "EcologicalPermits");
        }
    }
}
