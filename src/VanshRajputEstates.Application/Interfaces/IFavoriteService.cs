using VanshRajputEstates.Application.DTOs.Favorites;

namespace VanshRajputEstates.Application.Interfaces;

public interface IFavoriteService
{
    Task<List<string>> GetMyFavoriteSlugsAsync(string userId);
    Task<FavoriteToggleResultDto> ToggleAsync(string userId, string projectSlug);
}
