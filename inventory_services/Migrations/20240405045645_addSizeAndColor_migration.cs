using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace inventory.services.Migrations
{
    /// <inheritdoc />
    public partial class addSizeAndColor_migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Color_ColorID",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_Size_SizeID",
                table: "Items");

            migrationBuilder.DropTable(
                name: "Color");

            migrationBuilder.DropTable(
                name: "Size");

            migrationBuilder.CreateTable(
                name: "ItemColors",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemColors", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ItemSizes",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemSizes", x => x.ID);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Items_ItemColors_ColorID",
                table: "Items",
                column: "ColorID",
                principalTable: "ItemColors",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_ItemSizes_SizeID",
                table: "Items",
                column: "SizeID",
                principalTable: "ItemSizes",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_ItemColors_ColorID",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_ItemSizes_SizeID",
                table: "Items");

            migrationBuilder.DropTable(
                name: "ItemColors");

            migrationBuilder.DropTable(
                name: "ItemSizes");

            migrationBuilder.CreateTable(
                name: "Color",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Color", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Size",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Size", x => x.ID);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Color_ColorID",
                table: "Items",
                column: "ColorID",
                principalTable: "Color",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Size_SizeID",
                table: "Items",
                column: "SizeID",
                principalTable: "Size",
                principalColumn: "ID");
        }
    }
}
