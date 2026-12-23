using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCafe.DAL.Migrations;

/// <inheritdoc />
public partial class _20261223120435_AddCartAndCartItem : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "carts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_carts", x => x.Id);
                table.ForeignKey(
                    name: "FK_carts_customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "customers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "cartitems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CartId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FoodItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_cartitems", x => x.Id);
                table.ForeignKey(
                    name: "FK_cartitems_carts_CartId",
                    column: x => x.CartId,
                    principalTable: "carts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_cartitems_fooditems_FoodItemId",
                    column: x => x.FoodItemId,
                    principalTable: "fooditems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_cartitems_CartId_FoodItemId",
            table: "cartitems",
            columns: new[] { "CartId", "FoodItemId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_cartitems_FoodItemId",
            table: "cartitems",
            column: "FoodItemId");

        migrationBuilder.CreateIndex(
            name: "IX_carts_CustomerId",
            table: "carts",
            column: "CustomerId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "cartitems");

        migrationBuilder.DropTable(
            name: "carts");
    }
}
