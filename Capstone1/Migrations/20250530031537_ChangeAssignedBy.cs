using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone1.Migrations
{
    /// <inheritdoc />
    public partial class ChangeAssignedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedBy",
                table: "AssetAssigneds");

            migrationBuilder.AddColumn<int>(
                name: "AssignedByID",
                table: "AssetAssigneds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "Reowe+iWvlBLEaYYuwiZq7ZM02TaHtnQBvfmJMT2ATzuaDez5eLbXN15495W6EEi");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAssigneds_AssignedByID",
                table: "AssetAssigneds",
                column: "AssignedByID");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetAssigneds_Users_AssignedByID",
                table: "AssetAssigneds",
                column: "AssignedByID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetAssigneds_Users_AssignedByID",
                table: "AssetAssigneds");

            migrationBuilder.DropIndex(
                name: "IX_AssetAssigneds_AssignedByID",
                table: "AssetAssigneds");

            migrationBuilder.DropColumn(
                name: "AssignedByID",
                table: "AssetAssigneds");

            migrationBuilder.AddColumn<string>(
                name: "AssignedBy",
                table: "AssetAssigneds",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "V9QmJLZG/e6bJEJVQsmv9J35iFhGgvTc1X0AFARCMzUbIgODy3h0NAlLxQ6RstRO");
        }
    }
}
