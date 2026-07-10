using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalonManagementSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class SetupIdentityInfrastructureTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Customers_CustomerCID",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_CustomerCID",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "CustomerCID",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_CID",
                table: "Appointments",
                column: "CID");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Customers_CID",
                table: "Appointments",
                column: "CID",
                principalTable: "Customers",
                principalColumn: "CID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Customers_CID",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_CID",
                table: "Appointments");

            migrationBuilder.AddColumn<int>(
                name: "CustomerCID",
                table: "Appointments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_CustomerCID",
                table: "Appointments",
                column: "CustomerCID");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Customers_CustomerCID",
                table: "Appointments",
                column: "CustomerCID",
                principalTable: "Customers",
                principalColumn: "CID");
        }
    }
}
