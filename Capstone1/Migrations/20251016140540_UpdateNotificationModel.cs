using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capstone1.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNotificationModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_RequestReportForms_RequestID",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_RequestID",
                table: "Notifications");

            migrationBuilder.RenameColumn(
                name: "RequestID",
                table: "Notifications",
                newName: "Type");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Notifications",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<int>(
                name: "ActorUserId",
                table: "Notifications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EntityID",
                table: "Notifications",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "EntityType",
                table: "Notifications",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "RequestReportFormRequestID",
                table: "Notifications",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "Ype9kF+rKMqGvzcOc9cNH7czD84bt3CSq/+Bbp7XypvxYKtVmXPCrBxnH68Fy8UW");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ActorUserId",
                table: "Notifications",
                column: "ActorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_RequestReportFormRequestID",
                table: "Notifications",
                column: "RequestReportFormRequestID");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_RequestReportForms_RequestReportFormRequestID",
                table: "Notifications",
                column: "RequestReportFormRequestID",
                principalTable: "RequestReportForms",
                principalColumn: "RequestID");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Users_ActorUserId",
                table: "Notifications",
                column: "ActorUserId",
                principalTable: "Users",
                principalColumn: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_RequestReportForms_RequestReportFormRequestID",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Users_ActorUserId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_ActorUserId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_RequestReportFormRequestID",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "ActorUserId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "EntityID",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "EntityType",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "RequestReportFormRequestID",
                table: "Notifications");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Notifications",
                newName: "RequestID");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Notifications",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "Password",
                value: "eE7pKj6DBbe6j2Eqv7QWC0bZE6lNNm0PJb8y0VtZAj3e8zYAOfyUq9099PL4jIGn");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_RequestID",
                table: "Notifications",
                column: "RequestID");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_RequestReportForms_RequestID",
                table: "Notifications",
                column: "RequestID",
                principalTable: "RequestReportForms",
                principalColumn: "RequestID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
