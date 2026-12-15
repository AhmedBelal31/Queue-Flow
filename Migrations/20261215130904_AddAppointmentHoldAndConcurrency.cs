using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QueueFlow.Migrations;

/// <inheritdoc />
public partial class _20261215130904_AddAppointmentHoldAndConcurrency : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Appointments_ServedByEmployeeId",
            table: "Appointments");

        migrationBuilder.AddColumn<DateTime>(
            name: "EndDate",
            table: "Appointments",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<DateTime>(
            name: "HoldExpiresAt",
            table: "Appointments",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<byte[]>(
            name: "RowVersion",
            table: "Appointments",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]);

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_Employee_Date_Active",
            table: "Appointments",
            columns: new[] { "ServedByEmployeeId", "AppointmentDate" },
            unique: true,
            filter: "[Status] IN (1, 2, 3) AND [ServedByEmployeeId] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Appointments_Employee_Date_Active",
            table: "Appointments");

        migrationBuilder.DropColumn(
            name: "EndDate",
            table: "Appointments");

        migrationBuilder.DropColumn(
            name: "HoldExpiresAt",
            table: "Appointments");

        migrationBuilder.DropColumn(
            name: "RowVersion",
            table: "Appointments");

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_ServedByEmployeeId",
            table: "Appointments",
            column: "ServedByEmployeeId");
    }
}
