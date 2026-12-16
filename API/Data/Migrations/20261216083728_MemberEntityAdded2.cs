using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Data.Migrations;

/// <inheritdoc />
public partial class _20261216083728_MemberEntityAdded2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_AppUsers_MemberId",
            table: "AppUsers");

        migrationBuilder.AddColumn<string>(
            name: "AppUserId",
            table: "Members",
            type: "TEXT",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Members_AppUserId",
            table: "Members",
            column: "AppUserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AppUsers_MemberId",
            table: "AppUsers",
            column: "MemberId");

        migrationBuilder.AddForeignKey(
            name: "FK_Members_AppUsers_AppUserId",
            table: "Members",
            column: "AppUserId",
            principalTable: "AppUsers",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Members_AppUsers_AppUserId",
            table: "Members");

        migrationBuilder.DropIndex(
            name: "IX_Members_AppUserId",
            table: "Members");

        migrationBuilder.DropIndex(
            name: "IX_AppUsers_MemberId",
            table: "AppUsers");

        migrationBuilder.DropColumn(
            name: "AppUserId",
            table: "Members");

        migrationBuilder.CreateIndex(
            name: "IX_AppUsers_MemberId",
            table: "AppUsers",
            column: "MemberId",
            unique: true);
    }
}
