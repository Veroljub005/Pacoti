using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace KozmetickiSalon.Data;

public class Usluga
{
    public int UslugaId { get; set; }

    [Required(ErrorMessage = "Unesite naziv usluge.")]
    [StringLength(100, ErrorMessage = "Naziv može imati najviše 100 karaktera.")]
    public string Naziv { get; set; } = string.Empty;

    [Precision(18, 2)]
    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Unesite cenu od najmanje 0,01 RSD i najviše 9.999.999.999.999.999,99 RSD.")]
    public decimal Cena { get; set; }
}