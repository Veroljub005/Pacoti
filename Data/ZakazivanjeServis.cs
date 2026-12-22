using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace KozmetickiSalon.Data;

public record RezultatOperacije(bool Uspeh, string? Poruka = null)
{
    public static RezultatOperacije Uspesno() => new(true);
    public static RezultatOperacije Greska(string poruka) => new(false, poruka);
}

public class ZakazivanjeServis(ApplicationDbContext db)
{
    public const string PorukaZauzetTermin =
        "Neko je upravo zauzeo izabrani termin. Izaberite drugi slobodan termin.";

    public async Task<List<Termin>> SlobodniTerminiAsync(DateTime sada)
    {
        var danas = DateOnly.FromDateTime(sada);
        var vreme = TimeOnly.FromDateTime(sada);

        var termini = await db.Termini
            .AsNoTracking()
            .Where(t => t.Datum > danas || (t.Datum == danas && t.VremePocetka > vreme))
            .Where(t => !db.Zakazivanja.Any(z =>
                z.TerminId == t.TerminId && z.Status == StatusZakazivanja.Aktivno))
            .OrderBy(t => t.Datum)
            .ThenBy(t => t.VremePocetka)
            .ToListAsync();

        return termini.Where(t => t.JeUBuducnosti(sada)).ToList();
    }

    public async Task<RezultatOperacije> ZakaziAsync(
        string korisnikId, int uslugaId, int terminId, DateTime sada)
    {
        if (string.IsNullOrEmpty(korisnikId))
        {
            return RezultatOperacije.Greska("Prijavite se da biste zakazali termin.");
        }

        if (!await db.Usluge.AnyAsync(u => u.UslugaId == uslugaId))
        {
            return RezultatOperacije.Greska("Izabrana usluga više ne postoji.");
        }

        var termin = await db.Termini
            .AsNoTracking()
            .SingleOrDefaultAsync(t => t.TerminId == terminId);

        if (termin is null)
        {
            return RezultatOperacije.Greska("Izabrani termin ne postoji.");
        }

        if (!termin.JeUBuducnosti(sada))
        {
            return RezultatOperacije.Greska("Izabrani termin je već počeo ili prošao.");
        }

        if (await db.Zakazivanja.AnyAsync(z =>
                z.TerminId == terminId && z.Status == StatusZakazivanja.Aktivno))
        {
            return RezultatOperacije.Greska(PorukaZauzetTermin);
        }

        var zakazivanje = new Zakazivanje
        {
            KorisnikId = korisnikId,
            UslugaId = uslugaId,
            TerminId = terminId,
            Status = StatusZakazivanja.Aktivno
        };

        db.Zakazivanja.Add(zakazivanje);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // Filtrirani jedinstveni indeks je odbio drugo aktivno zakazivanje.
            db.Entry(zakazivanje).State = EntityState.Detached;
            return RezultatOperacije.Greska(PorukaZauzetTermin);
        }

        return RezultatOperacije.Uspesno();
    }

    public async Task<RezultatOperacije> OtkaziAsync(
        string korisnikId, int zakazivanjeId, DateTime sada)
    {
        var zakazivanje = await db.Zakazivanja
            .Include(z => z.Termin)
            .SingleOrDefaultAsync(z =>
                z.ZakazivanjeId == zakazivanjeId && z.KorisnikId == korisnikId);

        if (zakazivanje is null)
        {
            return RezultatOperacije.Greska("Rezervacija ne postoji.");
        }

        var razlog = zakazivanje.ProveriOtkazivanje(korisnikId, sada);
        if (razlog is not null)
        {
            return RezultatOperacije.Greska(razlog);
        }

        zakazivanje.Status = StatusZakazivanja.Otkazano;
        await db.SaveChangesAsync();

        return RezultatOperacije.Uspesno();
    }
}
