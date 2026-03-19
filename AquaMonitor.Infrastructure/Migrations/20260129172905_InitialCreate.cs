using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AquaMonitor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HydrologicalBalanceActs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MonitoringObjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PeriodStart = table.Column<DateTime>(type: "date", nullable: false),
                    PeriodEnd = table.Column<DateTime>(type: "date", nullable: false),
                    CalculationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualVolumeStart = table.Column<double>(type: "float", nullable: false),
                    ActualVolumeEnd = table.Column<double>(type: "float", nullable: false),
                    TotalIndustrialWithdrawal = table.Column<double>(type: "float", nullable: false),
                    TotalIndustrialDischarge = table.Column<double>(type: "float", nullable: false),
                    NaturalInflow = table.Column<double>(type: "float", nullable: false),
                    NaturalEvaporation = table.Column<double>(type: "float", nullable: false),
                    TotalInput = table.Column<double>(type: "float", nullable: false),
                    TotalOutput = table.Column<double>(type: "float", nullable: false),
                    TheoreticalEndVolume = table.Column<double>(type: "float", nullable: false),
                    DiscrepancyDelta = table.Column<double>(type: "float", nullable: false),
                    DiscrepancyPercentage = table.Column<double>(type: "float", nullable: false),
                    IsDisputed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HydrologicalBalanceActs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IndustryBranch",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndustryBranch", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pollutants",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CasNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EuNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsPriorityHazardous = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pollutants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiverBasins",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiverBasins", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WaterManagementWorks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    FlowDirection = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WaterManagementWorks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MonitoringSubjects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Edrpou = table.Column<string>(type: "nchar(8)", fixedLength: true, maxLength: 8, nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IndustryBranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitoringSubjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MonitoringSubjects_IndustryBranch_IndustryBranchId",
                        column: x => x.IndustryBranchId,
                        principalTable: "IndustryBranch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnvironmentalQualityStandards",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PollutantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WaterObjectType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "date", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "date", nullable: true),
                    RegulatoryDocument = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AnnualAverage_Value = table.Column<double>(type: "float", nullable: false),
                    AnnualAverage_Unit = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MAC_Value = table.Column<double>(type: "float", nullable: false),
                    MAC_Unit = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvironmentalQualityStandards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnvironmentalQualityStandards_Pollutants_PollutantId",
                        column: x => x.PollutantId,
                        principalTable: "Pollutants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MonitoringObjects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    StationCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WaterObjectType = table.Column<int>(type: "int", nullable: false),
                    IsHeavilyModifiedOrArtificial = table.Column<bool>(type: "bit", nullable: false),
                    RiverBasinId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    SurfaceAreaKm2 = table.Column<double>(type: "float", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitoringObjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MonitoringObjects_RiverBasins_RiverBasinId",
                        column: x => x.RiverBasinId,
                        principalTable: "RiverBasins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EcologicalPermits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermitNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IssueDate = table.Column<DateTime>(type: "date", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "date", nullable: false),
                    IssuingAuthority = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MonitoringSubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EcologicalPermits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EcologicalPermits_MonitoringSubjects_MonitoringSubjectId",
                        column: x => x.MonitoringSubjectId,
                        principalTable: "MonitoringSubjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WaterUsageReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ReportNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SubmissionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReportingPeriodStart = table.Column<DateTime>(type: "date", nullable: false),
                    ReportingPeriodEnd = table.Column<DateTime>(type: "date", nullable: false),
                    MonitoringSubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WaterUsageReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WaterUsageReports_MonitoringSubjects_MonitoringSubjectId",
                        column: x => x.MonitoringSubjectId,
                        principalTable: "MonitoringSubjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WaterQualityProtocols",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProtocolNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MonitoringObjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SamplingDate = table.Column<DateTime>(type: "date", nullable: false),
                    AnalysisDate = table.Column<DateTime>(type: "date", nullable: false),
                    LaboratoryName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WaterQualityProtocols", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WaterQualityProtocols_MonitoringObjects_MonitoringObjectId",
                        column: x => x.MonitoringObjectId,
                        principalTable: "MonitoringObjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PermitLimits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EcologicalPermitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WaterManagementWorkId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MonitoringObjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VolumeLimit = table.Column<double>(type: "float", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermitLimits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PermitLimits_EcologicalPermits_EcologicalPermitId",
                        column: x => x.EcologicalPermitId,
                        principalTable: "EcologicalPermits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HydrologicalBalance_IncludedReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BalanceActId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HydrologicalBalance_IncludedReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HydrologicalBalance_IncludedReports_HydrologicalBalanceActs_BalanceActId",
                        column: x => x.BalanceActId,
                        principalTable: "HydrologicalBalanceActs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HydrologicalBalance_IncludedReports_WaterUsageReports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "WaterUsageReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WaterUsageRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WaterUsageReportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MonitoringObjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WaterManagementWorkId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermitLimitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecordedFlowDirection = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RecordedSourceType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Volume = table.Column<double>(type: "float", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WaterUsageRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WaterUsageRecords_WaterUsageReports_WaterUsageReportId",
                        column: x => x.WaterUsageReportId,
                        principalTable: "WaterUsageReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QualityParameterResults",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WaterQualityProtocolId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PollutantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConcentrationValue = table.Column<double>(type: "float", nullable: false),
                    ConcentrationUnit = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MethodologyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsBelowLimitOfQuantification = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityParameterResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityParameterResults_Pollutants_PollutantId",
                        column: x => x.PollutantId,
                        principalTable: "Pollutants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityParameterResults_WaterQualityProtocols_WaterQualityProtocolId",
                        column: x => x.WaterQualityProtocolId,
                        principalTable: "WaterQualityProtocols",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EcologicalPermits_MonitoringSubjectId",
                table: "EcologicalPermits",
                column: "MonitoringSubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_EcologicalPermits_PermitNumber",
                table: "EcologicalPermits",
                column: "PermitNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvironmentalQualityStandards_PollutantId",
                table: "EnvironmentalQualityStandards",
                column: "PollutantId");

            migrationBuilder.CreateIndex(
                name: "IX_HydrologicalBalance_IncludedReports_BalanceActId",
                table: "HydrologicalBalance_IncludedReports",
                column: "BalanceActId");

            migrationBuilder.CreateIndex(
                name: "IX_HydrologicalBalance_IncludedReports_ReportId",
                table: "HydrologicalBalance_IncludedReports",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_IndustryBranch_Name",
                table: "IndustryBranch",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringObjects_Latitude_Longitude",
                table: "MonitoringObjects",
                columns: new[] { "Latitude", "Longitude" });

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringObjects_RiverBasinId",
                table: "MonitoringObjects",
                column: "RiverBasinId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringObjects_StationCode",
                table: "MonitoringObjects",
                column: "StationCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringSubjects_Edrpou",
                table: "MonitoringSubjects",
                column: "Edrpou",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringSubjects_IndustryBranchId",
                table: "MonitoringSubjects",
                column: "IndustryBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PermitLimits_EcologicalPermitId",
                table: "PermitLimits",
                column: "EcologicalPermitId");

            migrationBuilder.CreateIndex(
                name: "IX_Pollutants_CasNumber",
                table: "Pollutants",
                column: "CasNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pollutants_Name",
                table: "Pollutants",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_QualityParameterResults_PollutantId",
                table: "QualityParameterResults",
                column: "PollutantId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityParameterResults_WaterQualityProtocolId",
                table: "QualityParameterResults",
                column: "WaterQualityProtocolId");

            migrationBuilder.CreateIndex(
                name: "IX_RiverBasins_Name",
                table: "RiverBasins",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WaterQualityProtocols_MonitoringObjectId",
                table: "WaterQualityProtocols",
                column: "MonitoringObjectId");

            migrationBuilder.CreateIndex(
                name: "IX_WaterQualityProtocols_ProtocolNumber",
                table: "WaterQualityProtocols",
                column: "ProtocolNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WaterUsageRecords_WaterUsageReportId",
                table: "WaterUsageRecords",
                column: "WaterUsageReportId");

            migrationBuilder.CreateIndex(
                name: "IX_WaterUsageReports_MonitoringSubjectId",
                table: "WaterUsageReports",
                column: "MonitoringSubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_WaterUsageReports_ReportNumber",
                table: "WaterUsageReports",
                column: "ReportNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnvironmentalQualityStandards");

            migrationBuilder.DropTable(
                name: "HydrologicalBalance_IncludedReports");

            migrationBuilder.DropTable(
                name: "PermitLimits");

            migrationBuilder.DropTable(
                name: "QualityParameterResults");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "WaterManagementWorks");

            migrationBuilder.DropTable(
                name: "WaterUsageRecords");

            migrationBuilder.DropTable(
                name: "HydrologicalBalanceActs");

            migrationBuilder.DropTable(
                name: "EcologicalPermits");

            migrationBuilder.DropTable(
                name: "Pollutants");

            migrationBuilder.DropTable(
                name: "WaterQualityProtocols");

            migrationBuilder.DropTable(
                name: "WaterUsageReports");

            migrationBuilder.DropTable(
                name: "MonitoringObjects");

            migrationBuilder.DropTable(
                name: "MonitoringSubjects");

            migrationBuilder.DropTable(
                name: "RiverBasins");

            migrationBuilder.DropTable(
                name: "IndustryBranch");
        }
    }
}
