using VanshRajputEstates.Domain.Entities;

namespace VanshRajputEstates.Domain.Interfaces;

public interface IProjectRepository
{
    Task<List<Project>> GetAllAsync(CancellationToken ct = default);
    Task<Project?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<Project?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Project project, CancellationToken ct = default);
    void Update(Project project);
    void Remove(Project project);
    Task<bool> SlugExistsAsync(string slug, CancellationToken ct = default);
}
