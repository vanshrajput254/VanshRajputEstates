using VanshRajputEstates.Application.DTOs.Enquiries;
using VanshRajputEstates.Application.Interfaces;
using VanshRajputEstates.Domain.Entities;
using VanshRajputEstates.Domain.Enums;
using VanshRajputEstates.Domain.Exceptions;
using VanshRajputEstates.Domain.Interfaces;

namespace VanshRajputEstates.Application.Services;

public class EnquiryService : IEnquiryService
{
    private readonly IUnitOfWork _uow;

    public EnquiryService(IUnitOfWork uow) => _uow = uow;

    public async Task<EnquiryDto> CreateAsync(CreateEnquiryDto dto, string? userId)
    {
        Guid? projectId = null;
        if (!string.IsNullOrWhiteSpace(dto.ProjectSlug))
        {
            var project = await _uow.Projects.GetBySlugAsync(dto.ProjectSlug);
            projectId = project?.Id;
        }

        var enquiry = new Enquiry
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            Location = dto.Location,
            PropertyType = dto.PropertyType,
            Budget = dto.Budget,
            ProjectSlug = dto.ProjectSlug,
            ProjectId = projectId,
            UserId = userId,
            Status = LeadStatus.New,
            CreatedAt = DateTime.UtcNow,
        };

        await _uow.Enquiries.AddAsync(enquiry);
        await _uow.SaveChangesAsync();
        return MapToDto(enquiry);
    }

    public async Task<List<EnquiryDto>> GetAllAsync()
    {
        var list = await _uow.Enquiries.GetAllAsync();
        return list.Select(MapToDto).ToList();
    }

    public async Task<List<EnquiryDto>> GetMyEnquiriesAsync(string userId)
    {
        var list = await _uow.Enquiries.GetByUserIdAsync(userId);
        return list.Select(MapToDto).ToList();
    }

    public async Task<EnquiryDto> UpdateStatusAsync(Guid id, UpdateLeadStatusDto dto)
    {
        var enquiry = await _uow.Enquiries.GetByIdAsync(id)
            ?? throw new NotFoundException($"Enquiry '{id}' was not found.");

        if (Enum.TryParse<LeadStatus>(dto.Status, true, out var status))
        {
            enquiry.Status = status;
        }

        _uow.Enquiries.Update(enquiry);
        await _uow.SaveChangesAsync();
        return MapToDto(enquiry);
    }

    public async Task DeleteAsync(Guid id)
    {
        var enquiry = await _uow.Enquiries.GetByIdAsync(id)
            ?? throw new NotFoundException($"Enquiry '{id}' was not found.");
        _uow.Enquiries.Remove(enquiry);
        await _uow.SaveChangesAsync();
    }

    private static EnquiryDto MapToDto(Enquiry e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        Phone = e.Phone,
        Email = e.Email,
        Location = e.Location,
        PropertyType = e.PropertyType,
        Budget = e.Budget,
        ProjectSlug = e.ProjectSlug,
        Status = e.Status.ToString(),
        CreatedAt = e.CreatedAt,
    };
}
