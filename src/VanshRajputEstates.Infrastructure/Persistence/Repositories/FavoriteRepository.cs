using Microsoft.EntityFrameworkCore;
using VanshRajputEstates.Domain.Entities;
using VanshRajputEstates.Domain.Interfaces;

namespace VanshRajputEstates.Infrastructure.Persistence.Repositories;

public class FavoriteRepository : IFavoriteRepository
{
    private readonly AppDbContext _context;

    public FavoriteRepository(AppDbContext context) => _context = context;

    public async Task<List<Favorite>> GetByUserIdAsync(string userId, CancellationToken ct = default) =>
        await _context.Favorites
            .Include(f => f.Project)
            .Where(f => f.UserId == userId)
            .ToListAsync(ct);

    public async Task<Favorite?> FindAsync(string userId, Guid projectId, CancellationToken ct = default) =>
        await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.ProjectId == projectId, ct);

    public async Task AddAsync(Favorite favorite, CancellationToken ct = default) =>
        await _context.Favorites.AddAsync(favorite, ct);

    public void Remove(Favorite favorite) => _context.Favorites.Remove(favorite);
}
