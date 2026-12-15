using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QueueFlow.Migrations;

/// <inheritdoc />
public partial class _20261215114109_AddQueueTickets : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "QueueTickets",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                QueueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ServedByEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                TicketNumber = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CalledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QueueTickets", x => x.Id);
                table.ForeignKey(
                    name: "FK_QueueTickets_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_QueueTickets_Employees_ServedByEmployeeId",
                    column: x => x.ServedByEmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_QueueTickets_Queues_QueueId",
                    column: x => x.QueueId,
                    principalTable: "Queues",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_QueueTickets_CustomerId",
            table: "QueueTickets",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_QueueTickets_QueueId_TicketNumber",
            table: "QueueTickets",
            columns: new[] { "QueueId", "TicketNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_QueueTickets_ServedByEmployeeId",
            table: "QueueTickets",
            column: "ServedByEmployeeId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "QueueTickets");
    }
}
