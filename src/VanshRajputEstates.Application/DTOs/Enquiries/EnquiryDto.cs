namespace VanshRajputEstates.Application.DTOs.Enquiries;

public class EnquiryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? PropertyType { get; set; }
    public string? Budget { get; set; }
    public string? ProjectSlug { get; set; }
    public string Status { get; set; } = "New";
    public DateTime CreatedAt { get; set; }
}
