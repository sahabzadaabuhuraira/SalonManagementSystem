using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalonManagementSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class summary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DailyFinanceSummaries",
                columns: table => new
                {
                    SummaryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GrossRevenue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DepositsCollected = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalRemainingDues = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAppointmentsSettled = table.Column<int>(type: "int", nullable: false),
                    TimestampGenerated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyFinanceSummaries", x => x.SummaryID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailyFinanceSummaries");
        }
    }
}
