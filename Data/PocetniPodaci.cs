using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KozmetickiSalon.Data;

// Pri pokretanju u razvojnom okruženju (dotnet run) priprema bazu za rad:
// primenjuje migracije i ubacuje probne podatke koji još ne postoje.
// Postojeći podaci se nikada ne menjaju ni ne brišu, pa je bezbedno
// pokretati aplikaciju koliko god puta.
public static class PocetniPodaci
{
    public const string AdminEmail = "admin@salon.rs";
    public const string AdminLozinka = "Admin123!";
    public const string KlijentEmail = "klijent@salon.rs";
    public const string KlijentLozinka = "Klijent123!";

    private static readonly (string Naziv, decimal Cena)[] Usluge =
    [
        ("Manikir", 1500m),
        ("Pedikir", 1200m),
        ("Tretman lica", 3000m),
        ("Gel lak", 1800m),
        ("Oblikovanje obrva", 800m),
        ("Depilacija nogu", 2000m),
        ("Masaža lica", 2500m),
        ("Šminkanje", 3500m),
        ("Lifting trepavica", 2800m),
    ];

    private static readonly TimeOnly[] VremenaTermina =
    [
        new(9, 0), new(10, 30), new(12, 0), new(13, 30), new(15, 0), new(16, 30), new(18, 0),
    ];

    private const int BrojDanaUnapred = 30;

    public static async Task PripremiAsync(IServiceProvider servisi)
    {
        using var scope = servisi.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var korisnici = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var log = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(PocetniPodaci));

        // Pravi bazu ako ne postoji i primenjuje sve migracije koje fale.
        await db.Database.MigrateAsync();

        await DodajKorisnikaAsync(korisnici, log, AdminEmail, AdminLozinka, "Admin", "Salona", "Administrator");
        var noviKlijent = await DodajKorisnikaAsync(korisnici, log, KlijentEmail, KlijentLozinka, "Marija", "Petrović", "Klijent");

        if (!await db.Usluge.AnyAsync())
        {
            db.Usluge.AddRange(Usluge.Select(u => new Usluga { Naziv = u.Naziv, Cena = u.Cena }));
            await db.SaveChangesAsync();
            log.LogInformation("Seed: dodato {Broj} usluga.", Usluge.Length);
        }

        await DodajTermineAsync(db, log);

        if (noviKlijent is not null)
        {
            await DodajProbnaZakazivanjaAsync(db, log, noviKlijent);
        }
    }

    // Vraća korisnika samo ako je upravo napravljen; postojeći nalog se ne dira.
    private static async Task<ApplicationUser?> DodajKorisnikaAsync(
        UserManager<ApplicationUser> korisnici, ILogger log,
        string email, string lozinka, string ime, string prezime, string uloga)
    {
        if (await korisnici.FindByEmailAsync(email) is not null)
        {
            return null;
        }

        var korisnik = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Ime = ime,
            Prezime = prezime,
        };

        var rezultat = await korisnici.CreateAsync(korisnik, lozinka);
        if (rezultat.Succeeded)
        {
            rezultat = await korisnici.AddToRoleAsync(korisnik, uloga);
        }

        if (!rezultat.Succeeded)
        {
            throw new InvalidOperationException(
                $"Seed: nalog {email} nije napravljen: " + string.Join(" ", rezultat.Errors.Select(e => e.Description)));
        }

        log.LogInformation("Seed: napravljen nalog {Email} ({Uloga}).", email, uloga);
        return korisnik;
    }

    // Dodaje termine od sutra narednih 30 dana (ponedeljak–subota), samo one koji još ne postoje.
    private static async Task DodajTermineAsync(ApplicationDbContext db, ILogger log)
    {
        var sutra = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        var poslednji = sutra.AddDays(BrojDanaUnapred - 1);

        var postojeci = (await db.Termini
                .Where(t => t.Datum >= sutra && t.Datum <= poslednji)
                .Select(t => new { t.Datum, t.VremePocetka })
                .ToListAsync())
            .Select(t => (t.Datum, t.VremePocetka))
            .ToHashSet();

        var novi = new List<Termin>();
        for (var dan = sutra; dan <= poslednji; dan = dan.AddDays(1))
        {
            if (dan.DayOfWeek == DayOfWeek.Sunday)
            {
                continue;
            }

            foreach (var vreme in VremenaTermina)
            {
                if (!postojeci.Contains((dan, vreme)))
                {
                    novi.Add(new Termin { Datum = dan, VremePocetka = vreme });
                }
            }
        }

        if (novi.Count > 0)
        {
            db.Termini.AddRange(novi);
            await db.SaveChangesAsync();
            log.LogInformation("Seed: dodato {Broj} termina.", novi.Count);
        }
    }

    // Probni klijent dobija dva zakazivanja da "Moja zakazivanja" i admin pregled ne bi bili prazni.
    private static async Task DodajProbnaZakazivanjaAsync(ApplicationDbContext db, ILogger log, ApplicationUser klijent)
    {
        var sada = DateTime.Now;
        var danas = DateOnly.FromDateTime(sada);

        var slobodni = await db.Termini
            .Where(t => t.Datum > danas)
            .Where(t => !db.Zakazivanja.Any(z => z.TerminId == t.TerminId && z.Status == StatusZakazivanja.Aktivno))
            .OrderBy(t => t.Datum).ThenBy(t => t.VremePocetka)
            .Take(2)
            .ToListAsync();

        var usluge = await db.Usluge.OrderBy(u => u.UslugaId).Take(2).ToListAsync();

        var broj = Math.Min(slobodni.Count, usluge.Count);
        for (var i = 0; i < broj; i++)
        {
            db.Zakazivanja.Add(new Zakazivanje
            {
                KorisnikId = klijent.Id,
                TerminId = slobodni[i].TerminId,
                UslugaId = usluge[i].UslugaId,
                Status = StatusZakazivanja.Aktivno,
            });
        }

        if (broj > 0)
        {
            await db.SaveChangesAsync();
            log.LogInformation("Seed: dodato {Broj} probnih zakazivanja.", broj);
        }
    }
}
