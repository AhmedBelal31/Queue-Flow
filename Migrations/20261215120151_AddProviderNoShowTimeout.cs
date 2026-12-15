using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QueueFlow.Migrations;

/// <inheritdoc />
public partial class _20261215120151_AddProviderNoShowTimeout : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "NoShowTimeoutMinutes",
            table: "Providers",
            type: "int",
            nullable: false,
            defaultValue: 2);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "NoShowTimeoutMinutes",
            table: "Providers");
    }
}
