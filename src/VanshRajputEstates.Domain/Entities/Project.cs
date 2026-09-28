using VanshRajputEstates.Domain.Enums;

namespace VanshRajputEstates.Domain.Entities;

public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Locality { get; set; } = string.Empty;
    public PropertyType Type { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Configuration { get; set; } = string.Empty;
    public string StartingPrice { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; }

    // Visual tone used by the frontend's image system (dusk/ink/brass/bone)
    public string Variant { get; set; } = "dusk";
    public int Seed { get; set; }

    public string Tagline { get; set; } = string.Empty;
    public string Overview { get; set; } = string.Empty;

    public List<string> Highlights { get; set; } = new();
    public List<string> Amenities { get; set; } = new();
    public List<string> Photos { get; set; } = new();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<ProjectSpecification> Specifications { get; set; } = new();
    public List<Favorite> Favorites { get; set; } = new();
    public List<Enquiry> Enquiries { get; set; } = new();
}
