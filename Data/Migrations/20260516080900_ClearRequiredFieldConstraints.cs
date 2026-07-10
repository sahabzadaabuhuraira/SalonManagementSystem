using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalonManagementSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClearRequiredFieldConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentDetails_Appointments_AppointmentAID",
                table: "AppointmentDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentDetails_Employees_EmployeeEID",
                table: "AppointmentDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Customers_CustomerCID",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_AppointmentDetails_AppointmentAID",
                table: "AppointmentDetails");

            migrationBuilder.DropIndex(
                name: "IX_AppointmentDetails_EmployeeEID",
                table: "AppointmentDetails");

            migrationBuilder.DropColumn(
                name: "AppointmentAID",
                table: "AppointmentDetails");

            migrationBuilder.DropColumn(
                name: "EmployeeEID",
                table: "AppointmentDetails");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalBill",
                table: "Appointments",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentStatus",
                table: "Appointments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "CustomerCID",
                table: "Appointments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentDetails_AID",
                table: "AppointmentDetails",
                column: "AID");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentDetails_EID",
                table: "AppointmentDetails",
                column: "EID");

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentDetails_Appointments_AID",
                table: "AppointmentDetails",
                column: "AID",
                principalTable: "Appointments",
                principalColumn: "AID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentDetails_Employees_EID",
                table: "AppointmentDetails",
                column: "EID",
                principalTable: "Employees",
                principalColumn: "EID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Customers_CustomerCID",
                table: "Appointments",
                column: "CustomerCID",
                principalTable: "Customers",
                principalColumn: "CID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentDetails_Appointments_AID",
                table: "AppointmentDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentDetails_Employees_EID",
                table: "AppointmentDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Customers_CustomerCID",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_AppointmentDetails_AID",
                table: "AppointmentDetails");

            migrationBuilder.DropIndex(
                name: "IX_AppointmentDetails_EID",
                table: "AppointmentDetails");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalBill",
                table: "Appointments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PaymentStatus",
                table: "Appointments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CustomerCID",
                table: "Appointments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AppointmentAID",
                table: "AppointmentDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EmployeeEID",
                table: "AppointmentDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentDetails_AppointmentAID",
                table: "AppointmentDetails",
                column: "AppointmentAID");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentDetails_EmployeeEID",
                table: "AppointmentDetails",
                column: "EmployeeEID");

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentDetails_Appointments_AppointmentAID",
                table: "AppointmentDetails",
                column: "AppointmentAID",
                principalTable: "Appointments",
                principalColumn: "AID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentDetails_Employees_EmployeeEID",
                table: "AppointmentDetails",
                column: "EmployeeEID",
                principalTable: "Employees",
                principalColumn: "EID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Customers_CustomerCID",
                table: "Appointments",
                column: "CustomerCID",
                principalTable: "Customers",
                principalColumn: "CID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
