using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TerraKeepAPI.Migrations;

/// <inheritdoc />
public partial class _20261207110234_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                Username = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                Organization = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Presets",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                UserId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Conditions = table.Column<string>(type: "jsonb", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Presets", x => x.Id);
                table.ForeignKey(
                    name: "FK_Presets_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Habitats",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                ActivePresetId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                IotDeviceId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                ConnectionStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Offline"),
                LastSeenAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LatestTelemetry = table.Column<string>(type: "jsonb", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Habitats", x => x.Id);
                table.ForeignKey(
                    name: "FK_Habitats_Presets_ActivePresetId",
                    column: x => x.ActivePresetId,
                    principalTable: "Presets",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Habitats_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Alerts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                HabitatId = table.Column<Guid>(type: "uuid", nullable: false),
                Type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Severity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Message = table.Column<string>(type: "text", nullable: false),
                Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Active"),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                ResolvedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Alerts", x => x.Id);
                table.ForeignKey(
                    name: "FK_Alerts_Habitats_HabitatId",
                    column: x => x.HabitatId,
                    principalTable: "Habitats",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "DeviceCommandLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                HabitatId = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                CommandName = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Payload = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                ReturnedStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                ResponseMessage = table.Column<string>(type: "text", nullable: true),
                Timestamp = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DeviceCommandLogs", x => x.Id);
                table.ForeignKey(
                    name: "FK_DeviceCommandLogs_Habitats_HabitatId",
                    column: x => x.HabitatId,
                    principalTable: "Habitats",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_DeviceCommandLogs_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Alerts_HabitatId",
            table: "Alerts",
            column: "HabitatId");

        migrationBuilder.CreateIndex(
            name: "IX_DeviceCommandLogs_HabitatId",
            table: "DeviceCommandLogs",
            column: "HabitatId");

        migrationBuilder.CreateIndex(
            name: "IX_DeviceCommandLogs_Timestamp",
            table: "DeviceCommandLogs",
            column: "Timestamp");

        migrationBuilder.CreateIndex(
            name: "IX_DeviceCommandLogs_UserId",
            table: "DeviceCommandLogs",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Habitats_ActivePresetId",
            table: "Habitats",
            column: "ActivePresetId");

        migrationBuilder.CreateIndex(
            name: "IX_Habitats_IotDeviceId",
            table: "Habitats",
            column: "IotDeviceId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Habitats_Name_UserId",
            table: "Habitats",
            columns: new[] { "Name", "UserId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Habitats_UserId",
            table: "Habitats",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Presets_Name_UserId",
            table: "Presets",
            columns: new[] { "Name", "UserId" },
            unique: true)
            .Annotation("Npgsql:NullsDistinct", false);

        migrationBuilder.CreateIndex(
            name: "IX_Presets_UserId",
            table: "Presets",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: "Users",
            column: "Username",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Alerts");

        migrationBuilder.DropTable(
            name: "DeviceCommandLogs");

        migrationBuilder.DropTable(
            name: "Habitats");

        migrationBuilder.DropTable(
            name: "Presets");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
