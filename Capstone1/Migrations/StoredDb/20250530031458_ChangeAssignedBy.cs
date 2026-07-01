using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone1.Migrations.StoredDb
{
    /// <inheritdoc />
    public partial class ChangeAssignedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedBy",
                table: "DeletedAssetAssigneds");

            migrationBuilder.AddColumn<int>(
                name: "AssignedByID",
                table: "DeletedAssetAssigneds",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedByID",
                table: "DeletedAssetAssigneds");

            migrationBuilder.AddColumn<string>(
                name: "AssignedBy",
                table: "DeletedAssetAssigneds",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
