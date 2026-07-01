using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone1.Migrations
{
    /// <inheritdoc />
    public partial class AddLatituteAndLongitudeInRequestModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "NewLatitude",
                table: "RequestReportForms",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "NewLongitude",
                table: "RequestReportForms",
                type: "real",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "/wqArtATXs2aKxKlYLkdo3UEc0u8odeQhs/Qs84SQEL9enfI0PZTW4vK4+myz+cv");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NewLatitude",
                table: "RequestReportForms");

            migrationBuilder.DropColumn(
                name: "NewLongitude",
                table: "RequestReportForms");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "LaoSUmqFc83QP5rG5e+N3219CzdM8VFovCzvl27lBWSmZ6v355N2SFWfhPHsagP5");
        }
    }
}
