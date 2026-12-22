using Microsoft.EntityFrameworkCore;

namespace KozmetickiSalon.Data;

[Index(nameof(Datum), nameof(VremePocetka), IsUnique = true)]
public class Termin
{
    public int TerminId { get; set; }
    public DateOnly Datum { get; set; }
    public TimeOnly VremePocetka { get; set; }

    public bool JeUBuducnosti(DateTime sada)
    {
        return Datum.ToDateTime(VremePocetka) > sada;
    }
}