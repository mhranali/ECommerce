using ECommerce.UseCases.Common;
using ECommerce.UseCases.DTOs.Identity;

namespace ECommerce.UseCases.Contracts;

public interface IIdentityService
{
    Task<Result<IdentityUserResult>> FindUserByEmailAsync(string email, CancellationToken ct = default);

    Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default);

    Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct = default);

    Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default);

    Task<Result<AdderssDto>> GetUserAddressByEmailAsync(string email, CancellationToken ct = default);
    Task<Result<AdderssDto>> UpdateOrInsertUserAddressAsync(string email, AdderssDto addressDto, CancellationToken ct = default);
}
