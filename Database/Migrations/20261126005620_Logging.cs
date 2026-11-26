using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Database.Migrations;

/// <inheritdoc />
public partial class _20261126005620_Logging : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "logging");

        migrationBuilder.CreateTable(
            name: "CategoryLevels",
            schema: "logging",
            columns: table => new
            {
                Category = table.Column<string>(type: "text", nullable: false),
                Level = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CategoryLevels", x => x.Category);
            });

        migrationBuilder.CreateTable(
            name: "Entries",
            schema: "logging",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Level = table.Column<int>(type: "integer", nullable: false),
                Category = table.Column<string>(type: "text", nullable: false),
                Template = table.Column<string>(type: "text", nullable: false),
                Message = table.Column<string>(type: "text", nullable: false),
                Exception = table.Column<string>(type: "text", nullable: true),
                Properties = table.Column<string>(type: "jsonb", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Entries", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CategoryLevels",
            schema: "logging");

        migrationBuilder.DropTable(
            name: "Entries",
            schema: "logging");
    }
}
