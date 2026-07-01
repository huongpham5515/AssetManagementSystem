using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone1.Migrations.StoredDb
{
    /// <inheritdoc />
    public partial class DeleteUserAddQuantityToAsset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserID",
                table: "DeletedAssets");

            migrationBuilder.AddColumn<int>(
                name: "quantity",
                table: "DeletedAssets",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "quantity",
                table: "DeletedAssets");

            migrationBuilder.AddColumn<int>(
                name: "UserID",
                table: "DeletedAssets",
                type: "int",
                nullable: true);
        }
    }
}
