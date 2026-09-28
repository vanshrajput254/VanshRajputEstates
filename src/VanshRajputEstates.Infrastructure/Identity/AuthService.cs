using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using VanshRajputEstates.Application.DTOs.Auth;
using VanshRajputEstates.Application.Interfaces;

namespace VanshRajputEstates.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _config;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ITokenService tokenService,
        IConfiguration config)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _config = config;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existing = await _userManager.FindByEmailAsync(dto.Email);
        if (existing != null)
        {
            throw new InvalidOperationException("An account already exists with that email.");
        }

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            Name = dto.Name,
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        // Emails listed in appsettings.json under "AdminEmails" automatically
        // become Admin on registration — same idea as VITE_ADMIN_EMAILS in the frontend.
        var adminEmails = _config.GetSection("AdminEmails").Get<string[]>() ?? Array.Empty<string>();
        var role = adminEmails.Contains(dto.Email, StringComparer.OrdinalIgnoreCase) ? "Admin" : "User";

        if (!await _roleManager.RoleExistsAsync(role))
        {
            await _roleManager.CreateAsync(new IdentityRole(role));
        }
        await _userManager.AddToRoleAsync(user, role);

        return await BuildAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new UnauthorizedAccessException("Incorrect email or password.");

        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordValid)
        {
            throw new UnauthorizedAccessException("Incorrect email or password.");
        }

        return await BuildAuthResponseAsync(user);
    }

    private async Task<AuthResponseDto> BuildAuthResponseAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var (token, expiresAt) = _tokenService.GenerateToken(user.Id, user.Email!, user.Name, roles);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email!,
                Roles = roles.ToList(),
            },
        };
    }
}
