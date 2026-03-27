using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyWebStore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ausstattungsvariante",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Preis = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ausstattungsvariante", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Raum",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PersonenKapazitaet = table.Column<int>(type: "INTEGER", nullable: false),
                    Groesse = table.Column<int>(type: "INTEGER", nullable: false),
                    Standardbestuhlung = table.Column<string>(type: "TEXT", nullable: false),
                    Standardausstattung = table.Column<string>(type: "TEXT", nullable: false),
                    Halbtagpreis = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Raum", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Buchung",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RaumId = table.Column<int>(type: "INTEGER", nullable: false),
                    Datum = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsVormittag = table.Column<bool>(type: "INTEGER", nullable: false),
                    Basispreis = table.Column<decimal>(type: "TEXT", nullable: false),
                    Totalpreis = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buchung", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Buchung_Raum_RaumId",
                        column: x => x.RaumId,
                        principalTable: "Raum",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BuchungAusstattungen",
                columns: table => new
                {
                    BuchungId = table.Column<int>(type: "INTEGER", nullable: false),
                    AusstattungsvarianteId = table.Column<int>(type: "INTEGER", nullable: false),
                    Preis = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BuchungAusstattungen", x => new { x.BuchungId, x.AusstattungsvarianteId });
                    table.ForeignKey(
                        name: "FK_BuchungAusstattungen_Ausstattungsvariante_AusstattungsvarianteId",
                        column: x => x.AusstattungsvarianteId,
                        principalTable: "Ausstattungsvariante",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BuchungAusstattungen_Buchung_BuchungId",
                        column: x => x.BuchungId,
                        principalTable: "Buchung",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Ausstattungsvariante",
                columns: new[] { "Id", "Name", "Preis" },
                values: new object[,]
                {
                    { 1, "Beamer mit Leinwand", 50m },
                    { 2, "Flipchart", 20m },
                    { 3, "Samsung Flip 85\"", 80m },
                    { 4, "PC's an allen Teilnehmerplätzen", 150m },
                    { 5, "Reihenbestuhlung mit Tischen", 30m },
                    { 6, "Kinobestuhlung", 25m },
                    { 7, "U-Form Bestuhlung", 35m },
                    { 8, "Pausengetränke", 10m }
                });

            migrationBuilder.InsertData(
                table: "Raum",
                columns: new[] { "Id", "Groesse", "Halbtagpreis", "PersonenKapazitaet", "Standardausstattung", "Standardbestuhlung" },
                values: new object[,]
                {
                    { 1, 40, 150m, 20, "Whiteboard, WLAN", "Tischgruppe" },
                    { 2, 55, 120m, 30, "Beamer, Lautsprecher", "Blockbestuhlung" },
                    { 3, 30, 100m, 15, "Pinnwand", "Seminarbestuhlung" },
                    { 4, 70, 150m, 40, "Klimaanlage, Verdunkelungsvorhänge", "Seminarbestuhlung" },
                    { 5, 20, 70m, 10, "WLAN, Steckdosen an jedem Platz", "Tischkreis" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Buchung_RaumId",
                table: "Buchung",
                column: "RaumId");

            migrationBuilder.CreateIndex(
                name: "IX_BuchungAusstattungen_AusstattungsvarianteId",
                table: "BuchungAusstattungen",
                column: "AusstattungsvarianteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BuchungAusstattungen");

            migrationBuilder.DropTable(
                name: "Ausstattungsvariante");

            migrationBuilder.DropTable(
                name: "Buchung");

            migrationBuilder.DropTable(
                name: "Raum");
        }
    }
}
