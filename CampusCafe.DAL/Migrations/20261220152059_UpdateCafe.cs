using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCafe.DAL.Migrations;

/// <inheritdoc />
public partial class _20261220152059_UpdateCafe : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "password",
            table: "cafes",
            newName: "passwordHash");

        migrationBuilder.AddColumn<bool>(
            name: "IsApproved",
            table: "cafes",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "cafeName",
            table: "cafes",
            type: "nvarchar(25)",
            maxLength: 25,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsApproved",
            table: "cafes");

        migrationBuilder.DropColumn(
            name: "cafeName",
            table: "cafes");

        migrationBuilder.RenameColumn(
            name: "passwordHash",
            table: "cafes",
            newName: "password");
    }
}
