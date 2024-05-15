using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace inventory.services.Migrations
{
    /// <inheritdoc />
    public partial class itemunit2_migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Facotr",
                table: "ItemUnits",
                newName: "Factor");

            migrationBuilder.AddColumn<Guid>(
                name: "UnitID",
                table: "ItemUnits",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ItemUnits_UnitID",
                table: "ItemUnits",
                column: "UnitID");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemUnits_Units_UnitID",
                table: "ItemUnits",
                column: "UnitID",
                principalTable: "Units",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemUnits_Units_UnitID",
                table: "ItemUnits");

            migrationBuilder.DropIndex(
                name: "IX_ItemUnits_UnitID",
                table: "ItemUnits");

            migrationBuilder.DropColumn(
                name: "UnitID",
                table: "ItemUnits");

            migrationBuilder.RenameColumn(
                name: "Factor",
                table: "ItemUnits",
                newName: "Facotr");
        }
    }
}
