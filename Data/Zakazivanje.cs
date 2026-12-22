namespace KozmetickiSalon.Data;

public enum StatusZakazivanja
{
    Aktivno,
    Otkazano
}

public class Zakazivanje
{
    public int ZakazivanjeId { get; set; }

    public string KorisnikId { get; set; } = string.Empty;
    public ApplicationUser? Korisnik { get; set; }

    public int TerminId { get; set; }
    public Termin? Termin { get; set; }

    public int UslugaId { get; set; }
    public Usluga? Usluga { get; set; }

    public StatusZakazivanja Status { get; set; } = StatusZakazivanja.Aktivno;

    /// <summary>
    /// Vraća razlog zbog kog korisnik ne može da otkaže zakazivanje,
    /// ili null ako je otkazivanje dozvoljeno. Termin mora biti učitan.
    /// </summary>
    public string? ProveriOtkazivanje(string korisnikId, DateTime sada)
    {
        if (KorisnikId != korisnikId)
        {
            return "Rezervacija ne postoji.";
        }

        if (Status == StatusZakazivanja.Otkazano)
        {
            return "Rezervacija je već otkazana.";
        }

        if (Termin is null || !Termin.JeUBuducnosti(sada))
        {
            return "Termin je prošao, pa rezervacija ne može da se otkaže.";
        }

        return null;
    }
}
