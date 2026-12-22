using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KozmetickiSalon.Migrations
{
    /// <inheritdoc />
    public partial class DodajKorisnickeUloge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
                VALUES
                    ('rola-klijent', 'Klijent', 'KLIJENT', NEWID()),
                    ('rola-administrator', 'Administrator', 'ADMINISTRATOR', NEWID());

                INSERT INTO AspNetUserRoles (UserId, RoleId)
                SELECT Id, 'rola-klijent'
                FROM AspNetUsers;
                """
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DELETE FROM AspNetRoles
                WHERE Id IN ('rola-klijent', 'rola-administrator');
                """
            );
        }
    }
}
