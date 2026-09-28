using System.ComponentModel.DataAnnotations;

namespace VanshRajputEstates.Application.DTOs.Enquiries;

public class CreateEnquiryDto
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, Phone, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Location { get; set; }
    public string? PropertyType { get; set; }
    public string? Budget { get; set; }
    public string? ProjectSlug { get; set; }
}
