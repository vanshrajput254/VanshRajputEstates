using VanshRajputEstates.Application.DTOs.Projects;

namespace VanshRajputEstates.Application.Interfaces;

public interface IProjectService
{
    Task<List<ProjectDto>> GetAllAsync();
    Task<ProjectDto> GetBySlugAsync(string slug);
    Task<ProjectDto> CreateAsync(UpsertProjectDto dto);
    Task<ProjectDto> UpdateAsync(string slug, UpsertProjectDto dto);
    Task DeleteAsync(string slug);
    Task SeedDemoDataAsync();
}
