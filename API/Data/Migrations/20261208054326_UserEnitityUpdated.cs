using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Data.Migrations;

/// <inheritdoc />
public partial class _20261208054326_UserEnitityUpdated : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Emai",
            table: "AppUsers",
            newName: "Email");

        migrationBuilder.AddColumn<byte[]>(
            name: "PasswordHash",
            table: "AppUsers",
            type: "BLOB",
            nullable: false,
            defaultValue: new byte[0]);

        migrationBuilder.AddColumn<byte[]>(
            name: "PasswordSalt",
            table: "AppUsers",
            type: "BLOB",
            nullable: false,
            defaultValue: new byte[0]);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "PasswordHash",
            table: "AppUsers");

        migrationBuilder.DropColumn(
            name: "PasswordSalt",
            table: "AppUsers");

        migrationBuilder.RenameColumn(
            name: "Email",
            table: "AppUsers",
            newName: "Emai");
    }
}
