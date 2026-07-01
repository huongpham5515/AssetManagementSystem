using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone1.Migrations
{
    /// <inheritdoc />
    public partial class OTPCodeAndExpiryInUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OtpCode",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OtpExpiry",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                columns: new[] { "OtpCode", "OtpExpiry", "Password" },
                values: new object[] { null, null, "eE7pKj6DBbe6j2Eqv7QWC0bZE6lNNm0PJb8y0VtZAj3e8zYAOfyUq9099PL4jIGn" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OtpCode",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "OtpExpiry",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "7FkWfX9ye0okTl2C2954SAalP+pNtn7sxWwerkxHhhScW/bVhvExm9U2vwgwzWfF");
        }
    }
}
