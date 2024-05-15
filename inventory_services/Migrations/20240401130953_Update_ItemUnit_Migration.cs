using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace inventory.services.Migrations
{
    /// <inheritdoc />
    public partial class Update_ItemUnit_Migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PriceName",
                table: "Prices");

            migrationBuilder.AddColumn<Guid>(
                name: "PriceNameID",
                table: "Prices",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "PriceNames",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceNames", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PriceNames");

            migrationBuilder.DropColumn(
                name: "PriceNameID",
                table: "Prices");

            migrationBuilder.AddColumn<string>(
                name: "PriceName",
                table: "Prices",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
