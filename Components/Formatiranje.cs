using System.Globalization;

namespace KozmetickiSalon.Components;

/// <summary>Zajednički prikaz cena i datuma na srpskom (latinica).</summary>
public static class Formatiranje
{
    public static readonly CultureInfo Srpski = CultureInfo.GetCultureInfo("sr-Latn-RS");

    /// <summary>1500 → "1.500", 1500,50 → "1.500,50".</summary>
    public static string Iznos(decimal cena) =>
        cena % 1 == 0 ? cena.ToString("N0", Srpski) : cena.ToString("N2", Srpski);

    public static string Cena(decimal cena) => $"{Iznos(cena)} RSD";

    /// <summary>"ponedeljak, 07.12.2026."</summary>
    public static string DanIDatum(DateOnly datum) => datum.ToString("dddd, dd.MM.yyyy.", Srpski);

    /// <summary>"pon"</summary>
    public static string KratakDan(DateOnly datum) => datum.ToString("ddd", Srpski).TrimEnd('.');

    /// <summary>"dec"</summary>
    public static string KratakMesec(DateOnly datum) => datum.ToString("MMM", Srpski).TrimEnd('.');

    public static string Vreme(TimeOnly vreme) => vreme.ToString("HH:mm");
}
