namespace ECommerce.UseCases.Contracts;

public interface ITokenService
{
    string GenerateToken(string userId, string email, string userName, IReadOnlyList<string> roles);
}
