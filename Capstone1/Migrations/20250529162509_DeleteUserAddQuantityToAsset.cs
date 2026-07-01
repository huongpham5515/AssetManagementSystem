using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone1.Migrations
{
    /// <inheritdoc />
    public partial class DeleteUserAddQuantityToAsset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Users_UserID",
                table: "Assets");

            migrationBuilder.AddColumn<int>(
                name: "quantity",
                table: "Assets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleID", "RoleName" },
                values: new object[] { 7, "WarehouseStaff" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "lMLKCH267LImzHT6+d7n1Z2sjD1gUACnjovLwwHxJOlgJOq1WSd6WRC2qAUMpWVO");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Users_UserID",
                table: "Assets",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Users_UserID",
                table: "Assets");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 7);

            migrationBuilder.DropColumn(
                name: "quantity",
                table: "Assets");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "/wqArtATXs2aKxKlYLkdo3UEc0u8odeQhs/Qs84SQEL9enfI0PZTW4vK4+myz+cv");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Users_UserID",
                table: "Assets",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
