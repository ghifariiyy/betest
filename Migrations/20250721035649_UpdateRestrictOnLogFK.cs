using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarehouseAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRestrictOnLogFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryReturns_InventoryItems_InventoryItemId",
                table: "InventoryReturns");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateAdded",
                table: "InventoryItems",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_InventoryRequestItems_InventoryId",
                table: "InventoryRequestItems",
                column: "InventoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryRequestItems_InventoryItems_InventoryId",
                table: "InventoryRequestItems",
                column: "InventoryId",
                principalTable: "InventoryItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryReturns_InventoryItems_InventoryItemId",
                table: "InventoryReturns",
                column: "InventoryItemId",
                principalTable: "InventoryItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryRequestItems_InventoryItems_InventoryId",
                table: "InventoryRequestItems");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryReturns_InventoryItems_InventoryItemId",
                table: "InventoryReturns");

            migrationBuilder.DropIndex(
                name: "IX_InventoryRequestItems_InventoryId",
                table: "InventoryRequestItems");

            migrationBuilder.DropColumn(
                name: "DateAdded",
                table: "InventoryItems");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryReturns_InventoryItems_InventoryItemId",
                table: "InventoryReturns",
                column: "InventoryItemId",
                principalTable: "InventoryItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
