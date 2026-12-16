using System.ComponentModel.DataAnnotations;

namespace ClubEvents.Models;

public class Event
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime Date { get; set; }

    [Required]
    public string Location { get; set; } = string.Empty;

    public int MaxCapacity { get; set; }

    public int ClubId { get; set; }

    public Club Club { get; set; } = null!;

    public bool IsPublished { get; set; }

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
