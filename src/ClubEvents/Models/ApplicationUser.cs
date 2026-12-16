using Microsoft.AspNetCore.Identity;

namespace ClubEvents.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Club> OwnedClubs { get; set; } = new List<Club>();
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
