using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusCafe.DAL.Migrations;

/// <inheritdoc />
public partial class _20261223122232_AddOrderAndOrderItem : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "CafeId",
            table: "fooditems",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateTable(
            name: "orders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CafeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TotalAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_orders", x => x.Id);
                table.ForeignKey(
                    name: "FK_orders_cafes_CafeId",
                    column: x => x.CafeId,
                    principalTable: "cafes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_orders_customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "customers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "orderitems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FoodItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_orderitems", x => x.Id);
                table.ForeignKey(
                    name: "FK_orderitems_fooditems_FoodItemId",
                    column: x => x.FoodItemId,
                    principalTable: "fooditems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_orderitems_orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_fooditems_CafeId",
            table: "fooditems",
            column: "CafeId");

        migrationBuilder.CreateIndex(
            name: "IX_orderitems_FoodItemId",
            table: "orderitems",
            column: "FoodItemId");

        migrationBuilder.CreateIndex(
            name: "IX_orderitems_OrderId",
            table: "orderitems",
            column: "OrderId");

        migrationBuilder.CreateIndex(
            name: "IX_orders_CafeId",
            table: "orders",
            column: "CafeId");

        migrationBuilder.CreateIndex(
            name: "IX_orders_CustomerId",
            table: "orders",
            column: "CustomerId");

        migrationBuilder.AddForeignKey(
            name: "FK_fooditems_cafes_CafeId",
            table: "fooditems",
            column: "CafeId",
            principalTable: "cafes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_fooditems_cafes_CafeId",
            table: "fooditems");

        migrationBuilder.DropTable(
            name: "orderitems");

        migrationBuilder.DropTable(
            name: "orders");

        migrationBuilder.DropIndex(
            name: "IX_fooditems_CafeId",
            table: "fooditems");

        migrationBuilder.DropColumn(
            name: "CafeId",
            table: "fooditems");
    }
}
