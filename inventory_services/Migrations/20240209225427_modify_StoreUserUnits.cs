using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace inventory.services.Migrations
{
    /// <inheritdoc />
    public partial class modify_StoreUserUnits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Visability",
                table: "Users",
                newName: "Status");

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "Units",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "Stores",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Stores");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Users",
                newName: "Visability");
        }
    }
}
