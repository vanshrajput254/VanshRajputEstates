using VanshRajputEstates.Application.DTOs.Enquiries;

namespace VanshRajputEstates.Application.Interfaces;

public interface IEnquiryService
{
    Task<EnquiryDto> CreateAsync(CreateEnquiryDto dto, string? userId);
    Task<List<EnquiryDto>> GetAllAsync();
    Task<List<EnquiryDto>> GetMyEnquiriesAsync(string userId);
    Task<EnquiryDto> UpdateStatusAsync(Guid id, UpdateLeadStatusDto dto);
    Task DeleteAsync(Guid id);
}
