namespace VanshRajputEstates.Application.DTOs.Projects;

public class ProjectDto
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Locality { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Configuration { get; set; } = string.Empty;
    public string StartingPrice { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Variant { get; set; } = string.Empty;
    public int Seed { get; set; }
    public string Tagline { get; set; } = string.Empty;
    public string Overview { get; set; } = string.Empty;
    public List<string> Highlights { get; set; } = new();
    public List<string> Amenities { get; set; } = new();
    public List<ProjectSpecificationDto> Specifications { get; set; } = new();
    public List<string> Photos { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}
