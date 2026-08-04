using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Leave.Migrations
{
    /// <inheritdoc />
    public partial class ChangeActionByToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_leaveApprovalHistories_leaveRequests_LeaveRequestId",
                table: "leaveApprovalHistories");

            migrationBuilder.AlterColumn<string>(
                name: "ActionBy",
                table: "leaveApprovalHistories",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_leaveApprovalHistories_leaveRequests_LeaveRequestId",
                table: "leaveApprovalHistories",
                column: "LeaveRequestId",
                principalTable: "leaveRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_leaveApprovalHistories_leaveRequests_LeaveRequestId",
                table: "leaveApprovalHistories");

            migrationBuilder.AlterColumn<int>(
                name: "ActionBy",
                table: "leaveApprovalHistories",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_leaveApprovalHistories_leaveRequests_LeaveRequestId",
                table: "leaveApprovalHistories",
                column: "LeaveRequestId",
                principalTable: "leaveRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
