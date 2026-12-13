using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QueueFlow.Migrations;

/// <inheritdoc />
public partial class _20261213145412_AddAuthUsers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DELETE FROM Appointments; DELETE FROM Services; DELETE FROM Employees; DELETE FROM Providers; DELETE FROM Customers;");

        migrationBuilder.AddColumn<Guid>(
            name: "UserId",
            table: "Providers",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "UserId",
            table: "Employees",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UserId",
            table: "Customers",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Role = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Providers_UserId",
            table: "Providers",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Employees_UserId",
            table: "Employees",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Customers_UserId",
            table: "Customers",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Customers_Users_UserId",
            table: "Customers",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Employees_Users_UserId",
            table: "Employees",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Providers_Users_UserId",
            table: "Providers",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Customers_Users_UserId",
            table: "Customers");

        migrationBuilder.DropForeignKey(
            name: "FK_Employees_Users_UserId",
            table: "Employees");

        migrationBuilder.DropForeignKey(
            name: "FK_Providers_Users_UserId",
            table: "Providers");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropIndex(
            name: "IX_Providers_UserId",
            table: "Providers");

        migrationBuilder.DropIndex(
            name: "IX_Employees_UserId",
            table: "Employees");

        migrationBuilder.DropIndex(
            name: "IX_Customers_UserId",
            table: "Customers");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Providers");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Employees");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Customers");
    }
}
