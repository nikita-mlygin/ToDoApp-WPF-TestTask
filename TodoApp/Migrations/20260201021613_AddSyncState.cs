using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoApp.Migrations;

/// <inheritdoc />
public partial class AddSyncState : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "ExternalId",
            table: "Tasks",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsDeleted",
            table: "Tasks",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<DateTime>(
            name: "LastSyncedAt",
            table: "Tasks",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "SyncStaet",
            table: "Tasks",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<DateTime>(
            name: "UpdatedAt",
            table: "Tasks",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ExternalId",
            table: "Tasks");

        migrationBuilder.DropColumn(
            name: "IsDeleted",
            table: "Tasks");

        migrationBuilder.DropColumn(
            name: "LastSyncedAt",
            table: "Tasks");

        migrationBuilder.DropColumn(
            name: "SyncStaet",
            table: "Tasks");

        migrationBuilder.DropColumn(
            name: "UpdatedAt",
            table: "Tasks");
    }
}
