using VanshRajputEstates.Application.DTOs.Favorites;
using VanshRajputEstates.Application.Interfaces;
using VanshRajputEstates.Domain.Entities;
using VanshRajputEstates.Domain.Exceptions;
using VanshRajputEstates.Domain.Interfaces;

namespace VanshRajputEstates.Application.Services;

public class FavoriteService : IFavoriteService
{
    private readonly IUnitOfWork _uow;

    public FavoriteService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<string>> GetMyFavoriteSlugsAsync(string userId)
    {
        var favorites = await _uow.Favorites.GetByUserIdAsync(userId);
        return favorites.Select(f => f.Project.Slug).ToList();
    }

    public async Task<FavoriteToggleResultDto> ToggleAsync(string userId, string projectSlug)
    {
        var project = await _uow.Projects.GetBySlugAsync(projectSlug)
            ?? throw new NotFoundException($"Project '{projectSlug}' was not found.");

        var existing = await _uow.Favorites.FindAsync(userId, project.Id);
        if (existing != null)
        {
            _uow.Favorites.Remove(existing);
            await _uow.SaveChangesAsync();
            return new FavoriteToggleResultDto { IsFavorite = false };
        }

        var favorite = new Favorite
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ProjectId = project.Id,
            CreatedAt = DateTime.UtcNow,
        };
        await _uow.Favorites.AddAsync(favorite);
        await _uow.SaveChangesAsync();
        return new FavoriteToggleResultDto { IsFavorite = true };
    }
}
