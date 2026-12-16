using System.ComponentModel.DataAnnotations;

namespace ClubEvents.Models;

public class Club
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public ApplicationUser Owner { get; set; } = null!;

    public ICollection<Event> Events { get; set; } = new List<Event>();
}
