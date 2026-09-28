using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VanshRajputEstates.Application.DTOs.Favorites;
using VanshRajputEstates.Application.Interfaces;
using VanshRajputEstates.Domain.Exceptions;

namespace VanshRajputEstates.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;
    private readonly ICurrentUserService _currentUser;

    public FavoritesController(IFavoriteService favoriteService, ICurrentUserService currentUser)
    {
        _favoriteService = favoriteService;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<ActionResult<List<string>>> GetMine()
    {
        if (_currentUser.UserId is null) return Unauthorized();
        return Ok(await _favoriteService.GetMyFavoriteSlugsAsync(_currentUser.UserId));
    }

    [HttpPost("{slug}/toggle")]
    public async Task<ActionResult<FavoriteToggleResultDto>> Toggle(string slug)
    {
        if (_currentUser.UserId is null) return Unauthorized();
        try
        {
            return Ok(await _favoriteService.ToggleAsync(_currentUser.UserId, slug));
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
