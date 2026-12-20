using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCafe.DAL.Migrations;

/// <inheritdoc />
public partial class _20261220160223_UpdateCafeProperties : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "passwordHash",
            table: "cafes",
            newName: "PasswordHash");

        migrationBuilder.RenameColumn(
            name: "email",
            table: "cafes",
            newName: "Email");

        migrationBuilder.RenameColumn(
            name: "cafeName",
            table: "cafes",
            newName: "CafeName");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "cafes",
            newName: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "PasswordHash",
            table: "cafes",
            newName: "passwordHash");

        migrationBuilder.RenameColumn(
            name: "Email",
            table: "cafes",
            newName: "email");

        migrationBuilder.RenameColumn(
            name: "CafeName",
            table: "cafes",
            newName: "cafeName");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "cafes",
            newName: "id");
    }
}
