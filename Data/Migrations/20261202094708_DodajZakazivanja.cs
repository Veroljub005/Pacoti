using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KozmetickiSalon.Data.Migrations
{
    /// <inheritdoc />
    public partial class DodajZakazivanja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Zakazivanja",
                columns: table => new
                {
                    ZakazivanjeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KorisnikId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TerminId = table.Column<int>(type: "int", nullable: false),
                    UslugaId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zakazivanja", x => x.ZakazivanjeId);
                    table.ForeignKey(
                        name: "FK_Zakazivanja_AspNetUsers_KorisnikId",
                        column: x => x.KorisnikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Zakazivanja_Termini_TerminId",
                        column: x => x.TerminId,
                        principalTable: "Termini",
                        principalColumn: "TerminId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Zakazivanja_Usluge_UslugaId",
                        column: x => x.UslugaId,
                        principalTable: "Usluge",
                        principalColumn: "UslugaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Zakazivanja_KorisnikId",
                table: "Zakazivanja",
                column: "KorisnikId");

            migrationBuilder.CreateIndex(
                name: "IX_Zakazivanja_TerminId_Aktivno",
                table: "Zakazivanja",
                column: "TerminId",
                unique: true,
                filter: "[Status] = N'Aktivno'");

            migrationBuilder.CreateIndex(
                name: "IX_Zakazivanja_UslugaId",
                table: "Zakazivanja",
                column: "UslugaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Zakazivanja");
        }
    }
}
