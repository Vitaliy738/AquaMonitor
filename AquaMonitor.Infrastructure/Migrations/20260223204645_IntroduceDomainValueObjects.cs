using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AquaMonitor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IntroduceDomainValueObjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pollutants_Name",
                table: "Pollutants");

            migrationBuilder.DropIndex(
                name: "IX_PermitLimits_EcologicalPermitId",
                table: "PermitLimits");

            migrationBuilder.DropIndex(
                name: "IX_MonitoringSubjects_Edrpou",
                table: "MonitoringSubjects");

            migrationBuilder.DropIndex(
                name: "IX_EnvironmentalQualityStandards_PollutantId",
                table: "EnvironmentalQualityStandards");

            migrationBuilder.DropColumn(
                name: "ConcentrationUnit",
                table: "QualityParameterResults");

            migrationBuilder.DropColumn(
                name: "Edrpou",
                table: "MonitoringSubjects");

            migrationBuilder.DropColumn(
                name: "AnnualAverage_Unit",
                table: "EnvironmentalQualityStandards");

            migrationBuilder.DropColumn(
                name: "MAC_Unit",
                table: "EnvironmentalQualityStandards");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "WaterUsageReports",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "WaterUsageReports",
                newName: "DeactivatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "WaterQualityProtocols",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "WaterQualityProtocols",
                newName: "DeactivatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "WaterManagementWorks",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "WaterManagementWorks",
                newName: "DeactivatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Users",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "Users",
                newName: "DeactivatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "RiverBasins",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "RiverBasins",
                newName: "DeactivatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Pollutants",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "Pollutants",
                newName: "DeactivatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "MonitoringSubjects",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "MonitoringSubjects",
                newName: "DeactivatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "MonitoringObjects",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "MonitoringObjects",
                newName: "DeactivatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "IndustryBranch",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "IndustryBranch",
                newName: "DeactivatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "HydrologicalBalanceActs",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "HydrologicalBalanceActs",
                newName: "DeactivatedAt");

            migrationBuilder.RenameColumn(
                name: "WaterObjectType",
                table: "EnvironmentalQualityStandards",
                newName: "WaterMacroCategory");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "EnvironmentalQualityStandards",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "EnvironmentalQualityStandards",
                newName: "DeactivatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "EcologicalPermits",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "EcologicalPermits",
                newName: "DeactivatedAt");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "WaterManagementWorks",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "WaterManagementWorks",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "RiverBasins",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "EuNumber",
                table: "Pollutants",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Pollutants",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<string>(
                name: "StateCode",
                table: "Pollutants",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MonitoringSubjects",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "EdrpouCode",
                table: "MonitoringSubjects",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "KatottgCode",
                table: "MonitoringSubjects",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "KatottgCode",
                table: "MonitoringObjects",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "IndustryBranch",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<double>(
                name: "MAC_Value",
                table: "EnvironmentalQualityStandards",
                type: "float",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<double>(
                name: "AnnualAverage_Value",
                table: "EnvironmentalQualityStandards",
                type: "float",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AddColumn<double>(
                name: "Biota_Value",
                table: "EnvironmentalQualityStandards",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PNEC_Value",
                table: "EnvironmentalQualityStandards",
                type: "float",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WaterManagementWorks_Code",
                table: "WaterManagementWorks",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pollutants_EuNumber",
                table: "Pollutants",
                column: "EuNumber",
                unique: true,
                filter: "[EuNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Pollutants_Name",
                table: "Pollutants",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pollutants_StateCode",
                table: "Pollutants",
                column: "StateCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PermitLimits_EcologicalPermitId_WaterManagementWorkId_MonitoringObjectId",
                table: "PermitLimits",
                columns: new[] { "EcologicalPermitId", "WaterManagementWorkId", "MonitoringObjectId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringSubjects_EdrpouCode",
                table: "MonitoringSubjects",
                column: "EdrpouCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringObjects_KatottgCode",
                table: "MonitoringObjects",
                column: "KatottgCode");

            migrationBuilder.CreateIndex(
                name: "IX_IndustryBranch_Code",
                table: "IndustryBranch",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvironmentalQualityStandards_PollutantId_WaterMacroCategory_ValidFrom",
                table: "EnvironmentalQualityStandards",
                columns: new[] { "PollutantId", "WaterMacroCategory", "ValidFrom" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WaterManagementWorks_Code",
                table: "WaterManagementWorks");

            migrationBuilder.DropIndex(
                name: "IX_Pollutants_EuNumber",
                table: "Pollutants");

            migrationBuilder.DropIndex(
                name: "IX_Pollutants_Name",
                table: "Pollutants");

            migrationBuilder.DropIndex(
                name: "IX_Pollutants_StateCode",
                table: "Pollutants");

            migrationBuilder.DropIndex(
                name: "IX_PermitLimits_EcologicalPermitId_WaterManagementWorkId_MonitoringObjectId",
                table: "PermitLimits");

            migrationBuilder.DropIndex(
                name: "IX_MonitoringSubjects_EdrpouCode",
                table: "MonitoringSubjects");

            migrationBuilder.DropIndex(
                name: "IX_MonitoringObjects_KatottgCode",
                table: "MonitoringObjects");

            migrationBuilder.DropIndex(
                name: "IX_IndustryBranch_Code",
                table: "IndustryBranch");

            migrationBuilder.DropIndex(
                name: "IX_EnvironmentalQualityStandards_PollutantId_WaterMacroCategory_ValidFrom",
                table: "EnvironmentalQualityStandards");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "WaterManagementWorks");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "RiverBasins");

            migrationBuilder.DropColumn(
                name: "StateCode",
                table: "Pollutants");

            migrationBuilder.DropColumn(
                name: "EdrpouCode",
                table: "MonitoringSubjects");

            migrationBuilder.DropColumn(
                name: "KatottgCode",
                table: "MonitoringSubjects");

            migrationBuilder.DropColumn(
                name: "KatottgCode",
                table: "MonitoringObjects");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "IndustryBranch");

            migrationBuilder.DropColumn(
                name: "Biota_Value",
                table: "EnvironmentalQualityStandards");

            migrationBuilder.DropColumn(
                name: "PNEC_Value",
                table: "EnvironmentalQualityStandards");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "WaterUsageReports",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "WaterUsageReports",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "WaterQualityProtocols",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "WaterQualityProtocols",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "WaterManagementWorks",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "WaterManagementWorks",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "Users",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "Users",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "RiverBasins",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "RiverBasins",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "Pollutants",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "Pollutants",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "MonitoringSubjects",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "MonitoringSubjects",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "MonitoringObjects",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "MonitoringObjects",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "IndustryBranch",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "IndustryBranch",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "HydrologicalBalanceActs",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "HydrologicalBalanceActs",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "WaterMacroCategory",
                table: "EnvironmentalQualityStandards",
                newName: "WaterObjectType");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "EnvironmentalQualityStandards",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "EnvironmentalQualityStandards",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "EcologicalPermits",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "DeactivatedAt",
                table: "EcologicalPermits",
                newName: "DeletedAt");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "WaterManagementWorks",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConcentrationUnit",
                table: "QualityParameterResults",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "EuNumber",
                table: "Pollutants",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Pollutants",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MonitoringSubjects",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<string>(
                name: "Edrpou",
                table: "MonitoringSubjects",
                type: "nchar(8)",
                fixedLength: true,
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<double>(
                name: "MAC_Value",
                table: "EnvironmentalQualityStandards",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "AnnualAverage_Value",
                table: "EnvironmentalQualityStandards",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AnnualAverage_Unit",
                table: "EnvironmentalQualityStandards",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MAC_Unit",
                table: "EnvironmentalQualityStandards",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Pollutants_Name",
                table: "Pollutants",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_PermitLimits_EcologicalPermitId",
                table: "PermitLimits",
                column: "EcologicalPermitId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringSubjects_Edrpou",
                table: "MonitoringSubjects",
                column: "Edrpou",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvironmentalQualityStandards_PollutantId",
                table: "EnvironmentalQualityStandards",
                column: "PollutantId");
        }
    }
}
