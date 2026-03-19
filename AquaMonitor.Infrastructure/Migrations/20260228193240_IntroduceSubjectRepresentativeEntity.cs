using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AquaMonitor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IntroduceSubjectRepresentativeEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SubjectRepresentatives",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MonitoringSubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DeactivatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubjectRepresentatives", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubjectRepresentatives_MonitoringSubjects_MonitoringSubjectId",
                        column: x => x.MonitoringSubjectId,
                        principalTable: "MonitoringSubjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SubjectRepresentatives_MonitoringSubjectId",
                table: "SubjectRepresentatives",
                column: "MonitoringSubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectRepresentatives_UserId_MonitoringSubjectId",
                table: "SubjectRepresentatives",
                columns: new[] { "UserId", "MonitoringSubjectId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubjectRepresentatives");
        }
    }
}
