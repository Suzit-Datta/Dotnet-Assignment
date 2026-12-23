using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCafe.DAL.Migrations;

/// <inheritdoc />
public partial class _20261223114938_AddOnetoOneRelation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "profiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                AdminId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CafeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_profiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_profiles_admins_AdminId",
                    column: x => x.AdminId,
                    principalTable: "admins",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_profiles_cafes_CafeId",
                    column: x => x.CafeId,
                    principalTable: "cafes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_profiles_customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "customers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_profiles_AdminId",
            table: "profiles",
            column: "AdminId",
            unique: true,
            filter: "[AdminId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_profiles_CafeId",
            table: "profiles",
            column: "CafeId",
            unique: true,
            filter: "[CafeId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_profiles_CustomerId",
            table: "profiles",
            column: "CustomerId",
            unique: true,
            filter: "[CustomerId] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "profiles");
    }
}
