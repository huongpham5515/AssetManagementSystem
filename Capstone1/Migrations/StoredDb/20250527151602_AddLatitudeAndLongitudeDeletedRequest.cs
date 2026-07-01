using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone1.Migrations.StoredDb
{
    /// <inheritdoc />
    public partial class AddLatitudeAndLongitudeDeletedRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "NewLatitude",
                table: "DeletedRequestReportForms",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "NewLongitude",
                table: "DeletedRequestReportForms",
                type: "real",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NewLatitude",
                table: "DeletedRequestReportForms");

            migrationBuilder.DropColumn(
                name: "NewLongitude",
                table: "DeletedRequestReportForms");
        }
    }
}
