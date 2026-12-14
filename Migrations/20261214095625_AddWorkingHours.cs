using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QueueFlow.Migrations;

/// <inheritdoc />
public partial class _20261214095625_AddWorkingHours : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "WorkingHours",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProviderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DayOfWeek = table.Column<int>(type: "int", nullable: false),
                OpenTime = table.Column<TimeOnly>(type: "time", nullable: false),
                CloseTime = table.Column<TimeOnly>(type: "time", nullable: false),
                IsClosed = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkingHours", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkingHours_Providers_ProviderId",
                    column: x => x.ProviderId,
                    principalTable: "Providers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_WorkingHours_ProviderId_DayOfWeek",
            table: "WorkingHours",
            columns: new[] { "ProviderId", "DayOfWeek" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "WorkingHours");
    }
}
