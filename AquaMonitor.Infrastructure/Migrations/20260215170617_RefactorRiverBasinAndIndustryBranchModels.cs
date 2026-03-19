using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AquaMonitor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefactorRiverBasinAndIndustryBranchModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "RiverBasins",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "RiverBasins",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "IndustryBranch",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "IndustryBranch",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "RiverBasins");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "RiverBasins");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "IndustryBranch");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "IndustryBranch");
        }
    }
}
