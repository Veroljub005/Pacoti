using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KozmetickiSalon.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Usluga> Usluge => Set<Usluga>();
    public DbSet<Termin> Termini => Set<Termin>();
    public DbSet<Zakazivanje> Zakazivanja => Set<Zakazivanje>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Zakazivanje>(zakazivanje =>
        {
            zakazivanje.Property(z => z.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            // Jedan termin može imati najviše jedno aktivno zakazivanje.
            // Otkazani zapisi ostaju u istoriji i ne blokiraju termin.
            zakazivanje.HasIndex(z => z.TerminId)
                .IsUnique()
                .HasFilter("[Status] = N'Aktivno'")
                .HasDatabaseName("IX_Zakazivanja_TerminId_Aktivno");

            zakazivanje.HasOne(z => z.Korisnik)
                .WithMany()
                .HasForeignKey(z => z.KorisnikId)
                .OnDelete(DeleteBehavior.Cascade);

            zakazivanje.HasOne(z => z.Termin)
                .WithMany()
                .HasForeignKey(z => z.TerminId)
                .OnDelete(DeleteBehavior.Restrict);

            zakazivanje.HasOne(z => z.Usluga)
                .WithMany()
                .HasForeignKey(z => z.UslugaId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
