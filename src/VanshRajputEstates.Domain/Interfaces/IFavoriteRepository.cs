using VanshRajputEstates.Domain.Entities;

namespace VanshRajputEstates.Domain.Interfaces;

public interface IFavoriteRepository
{
    Task<List<Favorite>> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<Favorite?> FindAsync(string userId, Guid projectId, CancellationToken ct = default);
    Task AddAsync(Favorite favorite, CancellationToken ct = default);
    void Remove(Favorite favorite);
}
