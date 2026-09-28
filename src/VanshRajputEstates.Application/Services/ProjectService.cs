using VanshRajputEstates.Application.Common;
using VanshRajputEstates.Application.DTOs.Projects;
using VanshRajputEstates.Application.Interfaces;
using VanshRajputEstates.Domain.Entities;
using VanshRajputEstates.Domain.Enums;
using VanshRajputEstates.Domain.Exceptions;
using VanshRajputEstates.Domain.Interfaces;

namespace VanshRajputEstates.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _uow;

    public ProjectService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<ProjectDto>> GetAllAsync()
    {
        var projects = await _uow.Projects.GetAllAsync();
        return projects.Select(MapToDto).ToList();
    }

    public async Task<ProjectDto> GetBySlugAsync(string slug)
    {
        var project = await _uow.Projects.GetBySlugAsync(slug)
            ?? throw new NotFoundException($"Project '{slug}' was not found.");
        return MapToDto(project);
    }

    public async Task<ProjectDto> CreateAsync(UpsertProjectDto dto)
    {
        var baseSlug = Slugify.ToSlug(dto.Name);
        var slug = baseSlug;
        var suffix = 1;
        while (await _uow.Projects.SlugExistsAsync(slug))
        {
            slug = $"{baseSlug}-{suffix++}";
        }

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Slug = slug,
            Name = dto.Name,
            City = dto.City,
            Locality = dto.Locality,
            Type = ParseEnum<PropertyType>(dto.Type, PropertyType.Residential),
            Category = dto.Category,
            Configuration = dto.Configuration,
            StartingPrice = dto.StartingPrice,
            Status = ParseEnum<ProjectStatus>(dto.Status, ProjectStatus.NewLaunch),
            Variant = string.IsNullOrWhiteSpace(dto.Variant) ? "dusk" : dto.Variant,
            Seed = Slugify.SeedFrom(slug),
            Tagline = dto.Tagline,
            Overview = dto.Overview,
            Highlights = dto.Highlights ?? new(),
            Amenities = dto.Amenities ?? new(),
            Photos = dto.Photos ?? new(),
            CreatedAt = DateTime.UtcNow,
        };

        project.Specifications = (dto.Specifications ?? new())
            .Select(s => new ProjectSpecification { Id = Guid.NewGuid(), Label = s.Label, Value = s.Value, ProjectId = project.Id })
            .ToList();

        await _uow.Projects.AddAsync(project);
        await _uow.SaveChangesAsync();
        return MapToDto(project);
    }

    public async Task<ProjectDto> UpdateAsync(string slug, UpsertProjectDto dto)
    {
        var project = await _uow.Projects.GetBySlugAsync(slug)
            ?? throw new NotFoundException($"Project '{slug}' was not found.");

        project.Name = dto.Name;
        project.City = dto.City;
        project.Locality = dto.Locality;
        project.Type = ParseEnum<PropertyType>(dto.Type, project.Type);
        project.Category = dto.Category;
        project.Configuration = dto.Configuration;
        project.StartingPrice = dto.StartingPrice;
        project.Status = ParseEnum<ProjectStatus>(dto.Status, project.Status);
        project.Variant = string.IsNullOrWhiteSpace(dto.Variant) ? project.Variant : dto.Variant;
        project.Tagline = dto.Tagline;
        project.Overview = dto.Overview;
        project.Highlights = dto.Highlights ?? new();
        project.Amenities = dto.Amenities ?? new();
        project.Photos = dto.Photos ?? new();

        project.Specifications.Clear();
        foreach (var s in dto.Specifications ?? new())
        {
            project.Specifications.Add(new ProjectSpecification
            {
                Id = Guid.NewGuid(),
                Label = s.Label,
                Value = s.Value,
                ProjectId = project.Id,
            });
        }

        _uow.Projects.Update(project);
        await _uow.SaveChangesAsync();
        return MapToDto(project);
    }

    public async Task DeleteAsync(string slug)
    {
        var project = await _uow.Projects.GetBySlugAsync(slug)
            ?? throw new NotFoundException($"Project '{slug}' was not found.");
        _uow.Projects.Remove(project);
        await _uow.SaveChangesAsync();
    }

    public async Task SeedDemoDataAsync()
    {
        var existing = await _uow.Projects.GetAllAsync();
        if (existing.Count > 0) return;

        foreach (var demoProject in DemoProjects.All)
        {
            await _uow.Projects.AddAsync(demoProject);
        }
        await _uow.SaveChangesAsync();
    }

    private static TEnum ParseEnum<TEnum>(string? value, TEnum fallback) where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value)) return fallback;
        var normalized = value.Replace(" ", "").Replace("-", "");
        return Enum.TryParse<TEnum>(normalized, true, out var result) ? result : fallback;
    }

    private static ProjectDto MapToDto(Project p) => new()
    {
        Id = p.Id,
        Slug = p.Slug,
        Name = p.Name,
        City = p.City,
        Locality = p.Locality,
        Type = p.Type.ToString(),
        Category = p.Category,
        Configuration = p.Configuration,
        StartingPrice = p.StartingPrice,
        Status = p.Status.ToString(),
        Variant = p.Variant,
        Seed = p.Seed,
        Tagline = p.Tagline,
        Overview = p.Overview,
        Highlights = p.Highlights,
        Amenities = p.Amenities,
        Specifications = p.Specifications
            .Select(s => new ProjectSpecificationDto { Label = s.Label, Value = s.Value })
            .ToList(),
        Photos = p.Photos,
        CreatedAt = p.CreatedAt,
    };
}
