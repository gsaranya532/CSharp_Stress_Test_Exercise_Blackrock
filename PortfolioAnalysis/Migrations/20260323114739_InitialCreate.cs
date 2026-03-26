using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortfolioAnalysis.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CalculationLogs",
                columns: table => new
                {
                    RunId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RunDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DurationMs = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalculationLogs", x => x.RunId);
                });

            migrationBuilder.CreateTable(
                name: "CountryInputs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RunId = table.Column<int>(type: "int", nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PercentageChange = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryInputs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CountryInputs_CalculationLogs_RunId",
                        column: x => x.RunId,
                        principalTable: "CalculationLogs",
                        principalColumn: "RunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PortfolioResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RunId = table.Column<int>(type: "int", nullable: false),
                    PortfolioName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalLoanAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalCollateralValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ScenarioCollateralValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpectedLoss = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortfolioResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PortfolioResults_CalculationLogs_RunId",
                        column: x => x.RunId,
                        principalTable: "CalculationLogs",
                        principalColumn: "RunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CountryInputs_RunId",
                table: "CountryInputs",
                column: "RunId");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioResults_RunId",
                table: "PortfolioResults",
                column: "RunId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CountryInputs");

            migrationBuilder.DropTable(
                name: "PortfolioResults");

            migrationBuilder.DropTable(
                name: "CalculationLogs");
        }
    }
}
