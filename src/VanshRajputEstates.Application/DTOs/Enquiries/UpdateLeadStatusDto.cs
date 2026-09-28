using System.ComponentModel.DataAnnotations;

namespace VanshRajputEstates.Application.DTOs.Enquiries;

public class UpdateLeadStatusDto
{
    /// <summary>"New", "Contacted" or "Closed"</summary>
    [Required]
    public string Status { get; set; } = "New";
}
