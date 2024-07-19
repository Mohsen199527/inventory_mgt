using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace inventory.services.Migrations
{
    /// <inheritdoc />
    public partial class Add_Purchase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemUnits_Units_UnitID",
                table: "ItemUnits");

            migrationBuilder.CreateTable(
                name: "Purchases",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SupplierID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PostPaid = table.Column<bool>(type: "bit", nullable: false),
                    Details = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Purchases", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseLines",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurchaseID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemUnitID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StoreID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ItemID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseLines", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PurchaseLines_ItemUnits_ItemUnitID",
                        column: x => x.ItemUnitID,
                        principalTable: "ItemUnits",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PurchaseLines_Items_ItemID",
                        column: x => x.ItemID,
                        principalTable: "Items",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PurchaseLines_Purchases_PurchaseID",
                        column: x => x.PurchaseID,
                        principalTable: "Purchases",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseLines_Stores_StoreID",
                        column: x => x.StoreID,
                        principalTable: "Stores",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Prices_PriceNameID",
                table: "Prices",
                column: "PriceNameID");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseLines_ItemID",
                table: "PurchaseLines",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseLines_ItemUnitID",
                table: "PurchaseLines",
                column: "ItemUnitID");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseLines_PurchaseID",
                table: "PurchaseLines",
                column: "PurchaseID");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseLines_StoreID",
                table: "PurchaseLines",
                column: "StoreID");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemUnits_Units_UnitID",
                table: "ItemUnits",
                column: "UnitID",
                principalTable: "Units",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Prices_PriceNames_PriceNameID",
                table: "Prices",
                column: "PriceNameID",
                principalTable: "PriceNames",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemUnits_Units_UnitID",
                table: "ItemUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_Prices_PriceNames_PriceNameID",
                table: "Prices");

            migrationBuilder.DropTable(
                name: "PurchaseLines");

            migrationBuilder.DropTable(
                name: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_Prices_PriceNameID",
                table: "Prices");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemUnits_Units_UnitID",
                table: "ItemUnits",
                column: "UnitID",
                principalTable: "Units",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
