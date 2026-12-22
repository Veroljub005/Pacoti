using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KozmetickiSalon.Data.Migrations
{
    /// <inheritdoc />
    public partial class JedinstvenTermin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Termini_Datum_VremePocetka",
                table: "Termini",
                columns: new[] { "Datum", "VremePocetka" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Termini_Datum_VremePocetka",
                table: "Termini");
        }
    }
}
