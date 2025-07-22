using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarehouseAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryRequestTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryRequests_InventoryItems_InventoryItemId",
                table: "InventoryRequests");

            migrationBuilder.DropIndex(
                name: "IX_InventoryRequests_InventoryItemId",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "InventoryItemId",
                table: "InventoryRequests");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "InventoryRequests");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "InventoryRequests",
                newName: "Notes");

            migrationBuilder.CreateTable(
                name: "InventoryRequestItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    InventoryRequestId = table.Column<int>(type: "int", nullable: false),
                    InventoryId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryRequestItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryRequestItems_InventoryRequests_InventoryRequestId",
                        column: x => x.InventoryRequestId,
                        principalTable: "InventoryRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryRequestItems_InventoryRequestId",
                table: "InventoryRequestItems",
                column: "InventoryRequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryRequestItems");

            migrationBuilder.RenameColumn(
                name: "Notes",
                table: "InventoryRequests",
                newName: "Description");

            migrationBuilder.AddColumn<int>(
                name: "InventoryItemId",
                table: "InventoryRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "InventoryRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryRequests_InventoryItemId",
                table: "InventoryRequests",
                column: "InventoryItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryRequests_InventoryItems_InventoryItemId",
                table: "InventoryRequests",
                column: "InventoryItemId",
                principalTable: "InventoryItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
