using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TerraKeepAPI.Migrations;

/// <inheritdoc />
public partial class _20261211112822_ChangedDeviceLogAndPresetConditions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Users_Username",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "Username",
            table: "Users");

        migrationBuilder.AlterColumn<Guid>(
            name: "UserId",
            table: "DeviceCommandLogs",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AddColumn<string>(
            name: "Source",
            table: "DeviceCommandLogs",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateIndex(
            name: "IX_DeviceCommandLogs_Source",
            table: "DeviceCommandLogs",
            column: "Source");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_DeviceCommandLogs_Source",
            table: "DeviceCommandLogs");

        migrationBuilder.DropColumn(
            name: "Source",
            table: "DeviceCommandLogs");

        migrationBuilder.AddColumn<string>(
            name: "Username",
            table: "Users",
            type: "character varying(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AlterColumn<Guid>(
            name: "UserId",
            table: "DeviceCommandLogs",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: "Users",
            column: "Username",
            unique: true);
    }
}
