using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone1.Migrations
{
    /// <inheritdoc />
    public partial class AddAvailableQuantityInAssetModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AvailableQuantity",
                table: "Assets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "V9QmJLZG/e6bJEJVQsmv9J35iFhGgvTc1X0AFARCMzUbIgODy3h0NAlLxQ6RstRO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvailableQuantity",
                table: "Assets");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "lMLKCH267LImzHT6+d7n1Z2sjD1gUACnjovLwwHxJOlgJOq1WSd6WRC2qAUMpWVO");
        }
    }
}
