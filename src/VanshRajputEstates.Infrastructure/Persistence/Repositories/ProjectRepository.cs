using Microsoft.EntityFrameworkCore;
using VanshRajputEstates.Domain.Entities;
using VanshRajputEstates.Domain.Interfaces;

namespace VanshRajputEstates.Infrastructure.Persistence.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;

    public ProjectRepository(AppDbContext context) => _context = context;

    public async Task<List<Project>> GetAllAsync(CancellationToken ct = default) =>
        await _context.Projects
            .Include(p => p.Specifications)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);

    public async Task<Project?> GetBySlugAsync(string slug, CancellationToken ct = default) =>
        await _context.Projects
            .Include(p => p.Specifications)
            .FirstOrDefaultAsync(p => p.Slug == slug, ct);

    public async Task<Project?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.Projects
            .Include(p => p.Specifications)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task AddAsync(Project project, CancellationToken ct = default) =>
        await _context.Projects.AddAsync(project, ct);

    public void Update(Project project) => _context.Projects.Update(project);

    public void Remove(Project project) => _context.Projects.Remove(project);

    public async Task<bool> SlugExistsAsync(string slug, CancellationToken ct = default) =>
        await _context.Projects.AnyAsync(p => p.Slug == slug, ct);
}
