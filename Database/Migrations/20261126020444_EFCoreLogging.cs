using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Database.Migrations;

/// <inheritdoc />
public partial class _20261126020444_EFCoreLogging : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "EFCoreEntries",
            schema: "logging",
            columns: table => new
            {
                LogEntryId = table.Column<long>(type: "bigint", nullable: false),
                TargetTables = table.Column<string[]>(type: "text[]", nullable: false),
                Tags = table.Column<string[]>(type: "text[]", nullable: false),
                CommandText = table.Column<string>(type: "text", nullable: false),
                Parameters = table.Column<string>(type: "text", nullable: true),
                ElapsedMs = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EFCoreEntries", x => x.LogEntryId);
                table.ForeignKey(
                    name: "FK_EFCoreEntries_Entries_LogEntryId",
                    column: x => x.LogEntryId,
                    principalSchema: "logging",
                    principalTable: "Entries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EFCoreEntries",
            schema: "logging");
    }
}
