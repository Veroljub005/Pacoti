using Microsoft.AspNetCore.Identity;

namespace KozmetickiSalon.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    // [PersonalData] uključuje polje u preuzimanje ličnih podataka (Moj nalog → Moji podaci).
    [PersonalData]
    public string Ime { get; set; } = string.Empty;

    [PersonalData]
    public string Prezime { get; set; } = string.Empty;
}
