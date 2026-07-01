using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone1.Migrations
{
    /// <inheritdoc />
    public partial class ChangeAssetIdToNullableInRequestModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetMovements_Assets_AssetID",
                table: "AssetMovements");

            migrationBuilder.AlterColumn<int>(
                name: "AssetID",
                table: "RequestReportForms",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "LaoSUmqFc83QP5rG5e+N3219CzdM8VFovCzvl27lBWSmZ6v355N2SFWfhPHsagP5");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetMovements_Assets_AssetID",
                table: "AssetMovements",
                column: "AssetID",
                principalTable: "Assets",
                principalColumn: "AssetID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetMovements_Assets_AssetID",
                table: "AssetMovements");

            migrationBuilder.AlterColumn<int>(
                name: "AssetID",
                table: "RequestReportForms",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "JBd4WX9JxnO+ieQuVNnqjrWg8WZJYQROzlGpgttDSnwl18T1EypQyaViuvV4DLH0");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetMovements_Assets_AssetID",
                table: "AssetMovements",
                column: "AssetID",
                principalTable: "Assets",
                principalColumn: "AssetID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
