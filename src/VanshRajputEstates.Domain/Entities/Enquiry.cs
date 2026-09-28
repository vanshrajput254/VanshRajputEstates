using VanshRajputEstates.Domain.Enums;

namespace VanshRajputEstates.Domain.Entities;

public class Enquiry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? PropertyType { get; set; }
    public string? Budget { get; set; }

    public string? ProjectSlug { get; set; }
    public Guid? ProjectId { get; set; }

    // Nullable: the enquiry form can be submitted while logged out
    public string? UserId { get; set; }

    public LeadStatus Status { get; set; } = LeadStatus.New;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
