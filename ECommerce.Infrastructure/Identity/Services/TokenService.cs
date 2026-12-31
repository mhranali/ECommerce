using ECommerce.UseCases.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.Infrastructure.Identity.Services;

internal class TokenService : ITokenService
{
    private readonly JWTSettings _jwtSettings;

    public TokenService(IOptions<JWTSettings> jwtOptions)
    {
        _jwtSettings = jwtOptions.Value;

    }
    public string GenerateToken(string userId, string email, string userName, IReadOnlyList<string> roles)
    {
        //Claims
        var claims = new List<Claim>()
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Name, userName)
        };
        claims.AddRange(roles.Select(r=> new Claim(ClaimTypes.Role, r)));


        //signing credentials [secret key, algorithm]

        var secretKey = _jwtSettings.SecretKey;
        if (string.IsNullOrWhiteSpace(secretKey))
            throw new InvalidOperationException("JWT secret key is missing.");
        if (secretKey.Length < 30)
            throw new InvalidOperationException("JWT secret key is too short.");
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // issuer, audience, expiration

        var issuer = _jwtSettings.Issuer;
        var audience = _jwtSettings.Audience;
        var expirationInMinutes = _jwtSettings.ExpirationInMinutes;

        // Create the JWT token

        var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationInMinutes),
                signingCredentials: credentials
            );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class JWTSettings
{
    public string SecretKey { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public int ExpirationInMinutes { get; set; }
}

