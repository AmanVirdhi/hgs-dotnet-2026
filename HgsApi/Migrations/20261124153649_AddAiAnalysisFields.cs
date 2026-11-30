using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HgsApi.Migrations
{
    /// <inheritdoc />
    public partial class AddAiAnalysisFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ai_analysis_status",
                table: "hgsinfos",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ai_analyzed_at",
                table: "hgsinfos",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ai_category",
                table: "hgsinfos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ai_department",
                table: "hgsinfos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ai_priority",
                table: "hgsinfos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ai_recommendation",
                table: "hgsinfos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ai_summary",
                table: "hgsinfos",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ai_analysis_status",
                table: "hgsinfos");

            migrationBuilder.DropColumn(
                name: "ai_analyzed_at",
                table: "hgsinfos");

            migrationBuilder.DropColumn(
                name: "ai_category",
                table: "hgsinfos");

            migrationBuilder.DropColumn(
                name: "ai_department",
                table: "hgsinfos");

            migrationBuilder.DropColumn(
                name: "ai_priority",
                table: "hgsinfos");

            migrationBuilder.DropColumn(
                name: "ai_recommendation",
                table: "hgsinfos");

            migrationBuilder.DropColumn(
                name: "ai_summary",
                table: "hgsinfos");
        }
    }
}
