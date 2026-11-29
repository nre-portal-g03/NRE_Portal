using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialSqlServer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnergyTypes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProductionKwh = table.Column<float>(type: "real", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SharePercentage = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnergyTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Installations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Street = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    HouseNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Locality = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EnergyTypeId = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    OrientationDegrees = table.Column<double>(type: "float", nullable: false),
                    SlopeDegrees = table.Column<double>(type: "float", nullable: false),
                    LengthMeters = table.Column<double>(type: "float", nullable: false),
                    WidthMeters = table.Column<double>(type: "float", nullable: false),
                    IntegrationType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    PvCellType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Installations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Installations_EnergyTypes_EnergyTypeId",
                        column: x => x.EnergyTypeId,
                        principalTable: "EnergyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "EnergyTypes",
                columns: new[] { "Id", "Description", "Name", "ProductionKwh", "SharePercentage" },
                values: new object[,]
                {
                    { "biogaz", "Valorisation des déchets organiques agricoles et des boues d'épuration.", "Biogaz", 54000000f, 1.1f },
                    { "eolien", "Parcs de Collonges et Martigny, exposés aux vents de la vallée du Rhône.", "Éolien", 29000000f, 0.6f },
                    { "hydro", "Petites centrales au fil de l'eau et turbinage des réseaux d'eau potable.", "Mini-hydraulique", 186000000f, 3.8f },
                    { "pv", "Installations solaires sur toitures et en plaine, forte croissance en Valais.", "Photovoltaïque", 412000000f, 8.4f }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Installations_EnergyTypeId",
                table: "Installations",
                column: "EnergyTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Installations");

            migrationBuilder.DropTable(
                name: "EnergyTypes");
        }
    }
}
