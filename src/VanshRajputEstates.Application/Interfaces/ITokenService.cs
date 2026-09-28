namespace VanshRajputEstates.Application.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(string userId, string email, string name, IList<string> roles);
}
