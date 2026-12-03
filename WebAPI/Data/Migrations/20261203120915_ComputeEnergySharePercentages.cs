using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class ComputeEnergySharePercentages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EnergyTypes",
                keyColumn: "Id",
                keyValue: "biogaz",
                column: "SharePercentage",
                value: 7.929515f);

            migrationBuilder.UpdateData(
                table: "EnergyTypes",
                keyColumn: "Id",
                keyValue: "eolien",
                column: "SharePercentage",
                value: 4.2584434f);

            migrationBuilder.UpdateData(
                table: "EnergyTypes",
                keyColumn: "Id",
                keyValue: "hydro",
                column: "SharePercentage",
                value: 27.312777f);

            migrationBuilder.UpdateData(
                table: "EnergyTypes",
                keyColumn: "Id",
                keyValue: "pv",
                column: "SharePercentage",
                value: 60.499264f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EnergyTypes",
                keyColumn: "Id",
                keyValue: "biogaz",
                column: "SharePercentage",
                value: 1.1f);

            migrationBuilder.UpdateData(
                table: "EnergyTypes",
                keyColumn: "Id",
                keyValue: "eolien",
                column: "SharePercentage",
                value: 0.6f);

            migrationBuilder.UpdateData(
                table: "EnergyTypes",
                keyColumn: "Id",
                keyValue: "hydro",
                column: "SharePercentage",
                value: 3.8f);

            migrationBuilder.UpdateData(
                table: "EnergyTypes",
                keyColumn: "Id",
                keyValue: "pv",
                column: "SharePercentage",
                value: 8.4f);
        }
    }
}
