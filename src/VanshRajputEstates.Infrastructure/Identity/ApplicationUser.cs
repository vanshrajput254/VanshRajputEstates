using Microsoft.AspNetCore.Identity;

namespace VanshRajputEstates.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;
}
