using System.ComponentModel.DataAnnotations;

namespace VanshRajputEstates.Application.DTOs.Projects;

public class UpsertProjectDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;
    public string Locality { get; set; } = string.Empty;

    /// <summary>"Residential" or "Commercial"</summary>
    [Required]
    public string Type { get; set; } = "Residential";

    public string Category { get; set; } = string.Empty;
    public string Configuration { get; set; } = string.Empty;
    public string StartingPrice { get; set; } = string.Empty;

    /// <summary>"NewLaunch", "Ongoing" or "ReadyToMove"</summary>
    [Required]
    public string Status { get; set; } = "NewLaunch";

    /// <summary>Visual tone for the frontend: dusk / ink / brass / bone</summary>
    public string Variant { get; set; } = "dusk";

    public string Tagline { get; set; } = string.Empty;
    public string Overview { get; set; } = string.Empty;

    public List<string> Highlights { get; set; } = new();
    public List<string> Amenities { get; set; } = new();
    public List<ProjectSpecificationDto> Specifications { get; set; } = new();
    public List<string> Photos { get; set; } = new();
}
